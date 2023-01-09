using FitEventTracker.Data;
using FitEventTracker.Models;
using FitEventTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        public async Task<IActionResult> Index(int pageNumber = 1)
        {
            var CurrentUser = await _usersService.GetCurrentLoggedInUserAsync();

            var test = _context.EventsViewModel.AsQueryable();

            ViewData["CurrentUser"] = CurrentUser;

            return View(await PaginatedList<EventsViewModel>.CreateAsync(test, pageNumber, 3 ));
        }


        // GET: EventsViewModels/Details/5
        public async Task<IActionResult> Details(Guid? id)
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
            if (ModelState.IsValid)
            {
                eventsViewModel.Id = Guid.NewGuid();
                _context.Add(eventsViewModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(eventsViewModel);
        }

        // GET: EventsViewModels/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null || _context.EventsViewModel == null)
            {
                return NotFound();
            }

            var eventsViewModel = await _context.EventsViewModel.FindAsync(id);
            if (eventsViewModel == null)
            {
                return NotFound();
            }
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

        private bool EventsViewModelExists(Guid id)
        {
            return _context.EventsViewModel.Any(e => e.Id == id);
        }
    }
}