using FitEventTracker.Areas.Identity.Data;
using FitEventTracker.Data;
using FitEventTracker.Models;
using FitEventTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcPaging;
using PagedList;
using System.Security.Claims;

namespace FitEventTracker.Controllers
{
    [Authorize]
    public class EventsViewModelsController : Controller
    {
        private readonly IUsersService _usersService;
        private readonly IEventsService _eventsService;
        private readonly FitEventTrackerDbContext _context;

        public EventsViewModelsController(FitEventTrackerDbContext context, IUsersService userServices, IEventsService eventServices)
        {
            _context = context;
            _eventsService = eventServices;
            _usersService = userServices;
        }


        // GET: EventsViewModels 
        public async Task<IActionResult> Index(int ownedpageNumber = 1, int participedpageNumber = 1, int randompageNumber = 1)
        {
            var currentUser = await _usersService.GetCurrentUserAsync();
            var currentUserId = currentUser.Id;

            var ownedEvents = await _usersService.GetCurrentUserOwnedEventsAsync();
            var participedEvents = await _usersService.GetUserEventsAsync(currentUserId);
            var randomEvents = await _usersService.GetAllPossibleEventsForUser(currentUserId);

            if(randomEvents.Count() > 3)
            {
                randomEvents = randomEvents.Take(6);
            }

            ViewData["CurrentUserId"] = currentUserId;
            ViewData["OwnedEvents"] = await PaginatedList<EventsViewModel>.CreateAsync(ownedEvents, ownedpageNumber, 3);
            ViewData["ParticipedEvents"] = await PaginatedList<EventsViewModel>.CreateAsync(participedEvents, participedpageNumber, 3);
            ViewData["RandomEvents"] = await PaginatedList<EventsViewModel>.CreateAsync(randomEvents, randompageNumber, 3);

            return View();
        }


        // GET: EventsViewModels/Details/5
        public async Task<IActionResult> Details(Guid? id, int userPageNumber = 1, int ownerPageNumber = 1)
        {
            if (id == null || _context.EventsViewModel == null)
            {
                return NotFound();
            }

            var eventsViewModel = await _context.EventsViewModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (eventsViewModel == null)
            {
                return NotFound();
            }

            var currentUser = await _usersService.GetCurrentUserAsync();
            var currentUserId = currentUser.Id;


            // Check for ownership
            var isOwner = _usersService.IsUserAnOwnerOfEvent(currentUserId, id ?? default);
            ViewData["IsOwner"] = isOwner;

            // Check if event is joinable
            var isJoinable = !_usersService.IsUserInEvent(currentUserId, id ?? default);
            if (isOwner)
                isJoinable = false;
            ViewData["IsJoinable"] = isJoinable;

            // Check if is participant
            var isLeaveable = _usersService.IsUserInEvent(currentUserId, id ?? default);
            if (isOwner || isJoinable)
                isLeaveable = false;
            ViewData["isLeaveable"] = isLeaveable;

            // Get owners
            var owners = await _eventsService.GetEventOwners(eventsViewModel.Id);
            var ownersQueryable = owners.AsQueryable();
            var ownersList = await PaginatedList<FitEventTrackerUser>.CreateAsync(ownersQueryable, ownerPageNumber, 3);
            ViewData["OwnersList"] = ownersList;

            // Get possible users
            var users = await _eventsService.GetEventUsers(eventsViewModel.Id);
            var usersQueryable = users.AsQueryable();
            var usersList = await PaginatedList<FitEventTrackerUser>.CreateAsync(usersQueryable, userPageNumber, 3);
            ViewData["UsersList"] = usersList;

            return View(eventsViewModel);
        }

        // GET: EventsViewModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EventsViewModels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Address,Date,IsPaid")] EventsViewModel eventsViewModel)
        {
            if(eventsViewModel.Date < DateTime.Now)
                return View(eventsViewModel);

            if (ModelState.IsValid)
            {
                // Setup id to eventmodel
                eventsViewModel.Id = Guid.NewGuid();
                _context.Add(eventsViewModel);

                // Set current user to become owner of event
                var CurrentUser = await _usersService.GetCurrentUserAsync();
                var OwnerEvent = new OwnerEvent
                {
                    Owner = await _usersService.GetCurrentUserAsync(),
                    Event = eventsViewModel
                };
                _context.OwnerEvents.Add(OwnerEvent);
                CurrentUser.OwnerEvents.Add(OwnerEvent);
                eventsViewModel.OwnerEvents.Add(OwnerEvent);


                // Save db changes and return to main page
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            } 
            else
            {
                // Send errors
                foreach(var value in ModelState.Values)
                {
                    foreach(var error in value.Errors)
                    {
                        ModelState.AddModelError(String.Empty, error.ErrorMessage);
                    }
                }
            }

            return View(eventsViewModel);
        }

        // GET: EventsViewModels/Edit/5
        public async Task<IActionResult> Edit(Guid? id, int userPageNumber = 1, int ownerPageNumber = 1)
        {
            // Id request validation
            if (id == null || _context.EventsViewModel == null)
            {
                return NotFound();
            }

            // Retrieve event
            var eventsViewModel = await _context.EventsViewModel.FindAsync(id);
            if (eventsViewModel == null)
            {
                return NotFound();
            }

            // Get owners
            var owners = await _eventsService.GetEventOwners(eventsViewModel.Id);
            var ownersQueryable = owners.AsQueryable();
            var ownersList = await PaginatedList<FitEventTrackerUser>.CreateAsync(ownersQueryable, ownerPageNumber, 3);
            ViewData["OwnersList"] = ownersList;

            // Get possible users
            var users = await _eventsService.GetEventUsers(eventsViewModel.Id);
            var usersQueryable = users.AsQueryable();
            var usersList = await PaginatedList<FitEventTrackerUser>.CreateAsync(usersQueryable, userPageNumber, 3);
            ViewData["UsersList"] = usersList;

            return View(eventsViewModel);
        }

        // POST: EventsViewModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Description,Address,Date,IsPaid")] EventsViewModel eventsViewModel)
        {
            if (id != eventsViewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eventsViewModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventsViewModelExists(eventsViewModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(eventsViewModel);
        }

        // GET: EventsViewModels/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null || _context.EventsViewModel == null)
            {
                return NotFound();
            }

            var eventsViewModel = await _context.EventsViewModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (eventsViewModel == null)
            {
                return NotFound();
            }

            return View(eventsViewModel);
        }

        // POST: EventsViewModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            if (_context.EventsViewModel == null)
            {
                return Problem("Entity set 'FitEventTrackerDbContext.EventsViewModel'  is null.");
            }
            var eventsViewModel = await _context.EventsViewModel.FindAsync(id);
            if (eventsViewModel != null)
            {
                _context.EventsViewModel.Remove(eventsViewModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EventsList(string userid, int pagenumber = 1)
        {
            var Events = await _usersService.GetAllPossibleEventsForUser(userid);
            ViewData["Events"] = await PaginatedList<EventsViewModel>.CreateAsync(Events, pagenumber, 9);

            return View();
        }

        private bool EventsViewModelExists(Guid id)
        {
            return _context.EventsViewModel.Any(e => e.Id == id);
        }
    }
}