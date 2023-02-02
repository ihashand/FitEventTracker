using FitEventTracker.Areas.Identity.Data;
using FitEventTracker.Data;
using FitEventTracker.Models;
using FitEventTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitEventTracker.Controllers
{
    [Authorize]
    public class FitEventTrackerUserController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUsersService _usersService;
        private readonly IEventsService _eventsService;
        private readonly FitEventTrackerDbContext _context;

        public FitEventTrackerUserController(ILogger<HomeController> logger, FitEventTrackerDbContext context, IUsersService userServices, IEventsService eventServices)
        {
            _logger = logger;
            _usersService = userServices;
            _eventsService = eventServices;
            _context = context;
        }

        public async Task<IActionResult> Profile(string userId, int ownedEventsPageNumber = 1, int participedEventsPageNumber = 1)
        {
            var user = await _usersService.GetUserByIDAsync(userId);

            var OwnedEvents = await _usersService.GetUserOwnedEvents(user.Id);
            var ParticipedEvents = await _usersService.GetUserEventsAsync(user.Id);

            ViewData["OwnedEvents"] = await PaginatedList<EventsViewModel>.CreateAsync(OwnedEvents, ownedEventsPageNumber, 3);
            ViewData["ParticipedEvents"] = await PaginatedList<EventsViewModel>.CreateAsync(ParticipedEvents, participedEventsPageNumber, 3);

            return View(user);
        }

      
        public async Task<IActionResult> AddUserToEvent(string userEmail, Guid eventid)
        {
            // Check if not null
            if(String.IsNullOrEmpty(userEmail))
            {
                _logger.LogError("Userid provided to AddUserToEvent() is null");
                return NotFound();
            }

            // Find user
            var user = _context.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null)
                return RedirectToAction("Edit", "EventsViewModels", new { id = eventid });

            // User is already in event or it's an owner
            if (_usersService.IsUserInEvent(user.Id, eventid) || _usersService.IsUserAnOwnerOfEvent(user.Id, eventid))
                return RedirectToAction("Details", "EventsViewModels", new { id = eventid });

            // Add user to event via database
            _context.UserEvents.Add(new Models.UserEvent { UserId = user.Id, EventId = eventid });
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "EventsViewModels", new { id = eventid });
        }


        public async Task<IActionResult> RemoveUserFromEvent(string userid, Guid eventid)
        {
            // Check if not null
            if (String.IsNullOrEmpty(userid))
            {
                _logger.LogError("Userid provided to AddUserToEvent() is null");
                return NotFound();
            }

            if (_usersService.IsUserInEvent(userid, eventid))
            {
                var userEvent = _context.UserEvents.FirstOrDefault(ue =>
                ue.UserId == userid &&
                ue.EventId == eventid);

                if(userEvent != null)
                {
                    _context.UserEvents.Remove(userEvent);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction("Edit", "EventsViewModels", new { id = eventid });
        }


        public async Task<IActionResult> AddOwnerToEvent(string ownerEmail, Guid eventid)
        {
            // Check if not null
            if (String.IsNullOrEmpty(ownerEmail))
            {
                _logger.LogError("Userid provided to AddUserToEvent() is null");
                return NotFound();
            }

            // Find user
            var user = _context.Users.FirstOrDefault(u => u.Email == ownerEmail);
            if (user == null)
                return new EmptyResult();

            if(_usersService.IsUserAnOwnerOfEvent(user.Id, eventid))
                return RedirectToAction("Edit", "EventsViewModels", new { id = eventid });

            // If user is already a participant, remove him from UserEvent and then put him into OwnerEvent
            if (_usersService.IsUserInEvent(user.Id, eventid))
            {
                var userEvent = _context.UserEvents.FirstOrDefault(ue =>
                ue.UserId == user.Id &&
                ue.EventId == eventid);

                if (userEvent != null)
                {
                    _context.UserEvents.Remove(userEvent);
                    _context.SaveChanges();
                }
            }

            _context.OwnerEvents.Add(new Models.OwnerEvent { OwnerId = user.Id, EventId = eventid });
            await _context.SaveChangesAsync();

            return RedirectToAction("Edit", "EventsViewModels", new { id = eventid });
        }


        public async Task<IActionResult> RemoveOwnerFromEvent(string userid, Guid eventid)
        {
            // Check if not null
            if (String.IsNullOrEmpty(userid))
            {
                _logger.LogError("Userid provided to AddUserToEvent() is null");
                return NotFound();
            }

            if (_usersService.IsUserAnOwnerOfEvent(userid, eventid))
            {
                var userEvent = _context.OwnerEvents.FirstOrDefault(ue =>
                ue.OwnerId == userid &&
                ue.EventId == eventid);

                if (userEvent != null)
                {
                    _context.OwnerEvents.Remove(userEvent);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction("Edit", "EventsViewModels", new { id = eventid});
        }


        public async Task<IActionResult> LeaveEvent(string userid, Guid eventid)
        {
            // Check if not null
            if (String.IsNullOrEmpty(userid))
            {
                _logger.LogError("Userid provided to AddUserToEvent() is null");
                return NotFound();
            }

            if (_usersService.IsUserInEvent(userid, eventid))
            {
                var userEvent = _context.UserEvents.FirstOrDefault(ue =>
                ue.UserId == userid &&
                ue.EventId == eventid);

                if (userEvent != null)
                {
                    _context.UserEvents.Remove(userEvent);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction("Index", "EventsViewModels");
        }

    }
}
