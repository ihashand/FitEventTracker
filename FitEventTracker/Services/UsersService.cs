using FitEventTracker.Areas.Identity.Data;
using FitEventTracker.Data;
using FitEventTracker.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FitEventTracker.Services
{
    public interface IUsersService
    {
        public Task<IQueryable<FitEventTrackerUser>> GetAllUsersAsync();
        public Task<FitEventTrackerUser> GetUserByIDAsync(string userId);
        public Task<FitEventTrackerUser> GetUserByUsernameAsync(string Nickname);
        public Task<FitEventTrackerUser> GetCurrentUserAsync();
        public Task<IQueryable<EventsViewModel>> GetUserEventsAsync(string userId);
        public Task<IQueryable<EventsViewModel>> GetCurrentUserEventsAsync();
        public Task<IQueryable<EventsViewModel>> GetUserOwnedEvents(string userId);
        public Task<IQueryable<EventsViewModel>> GetCurrentUserOwnedEventsAsync();
        public Task<IQueryable<EventsViewModel>> GetAllPossibleEventsForUser(string userId);
        public bool IsUserInEvent(string userid, Guid eventid);
        public bool IsUserAnOwnerOfEvent(string userid, Guid eventid);
    }

    public class UsersService : IUsersService
    {
        private readonly FitEventTrackerDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsersService(FitEventTrackerDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IQueryable<FitEventTrackerUser>> GetAllUsersAsync()
        {
            return _context.Users.AsQueryable();
        }

        public async Task<FitEventTrackerUser> GetUserByIDAsync(string userId)
        {
            var user = await _context.Users.SingleOrDefaultAsync(x => x.Id == userId);

            if (user == null)
                throw new ArgumentNullException("GetUserByIDAsync(null) called");
            else
                return user;
        }

        public async Task<FitEventTrackerUser> GetUserByUsernameAsync(string Username)
        {
            var user = await _context.Users.SingleOrDefaultAsync(x => x.UserName == Username);

            if (user == null)
                throw new ArgumentNullException("GetUserByUsernameAsync(null) called");
            else
                return user;
        }

        public async Task<FitEventTrackerUser> GetCurrentUserAsync()
        {
            if (_httpContextAccessor.HttpContext == null)
                throw new ArgumentNullException("HttpContext is null");

            var loggedUserId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userModel = await GetUserByIDAsync(loggedUserId);

            if(userModel == null)
                throw new ArgumentNullException("GetUserByUsernameAsync(null) called");

            return userModel;
        }

        public async Task<IQueryable<EventsViewModel>> GetUserEventsAsync(string userId)
        {
            return _context.UserEvents
                .Include(oe => oe.Event)
                .Where(oe => oe.UserId == userId)
                .Select(oe => oe.Event)
                .AsQueryable();
        }

        public async Task<IQueryable<EventsViewModel>> GetCurrentUserEventsAsync()
        {
            var user = await GetCurrentUserAsync();
            return _context.UserEvents
                .Include(oe => oe.Event)
                .Where(oe => oe.UserId == user.Id)
                .Select(oe => oe.Event)
                .AsQueryable();
        }

        public async Task<IQueryable<EventsViewModel>> GetUserOwnedEvents(string userId)
        {
            return _context.OwnerEvents
                .Include(oe => oe.Event)
                .Where(oe => oe.OwnerId == userId)
                .Select(oe => oe.Event)
                .AsQueryable();
        }

        public async Task<IQueryable<EventsViewModel>> GetCurrentUserOwnedEventsAsync()
        {
            var user = await GetCurrentUserAsync();
            return _context.OwnerEvents
                .Include(oe => oe.Event)
                .Where(oe => oe.OwnerId == user.Id)
                .Select(oe => oe.Event)
                .AsQueryable();
        }

        public async Task<IQueryable<EventsViewModel>> GetAllPossibleEventsForUser(string userId)
        {
            var user = await GetUserByIDAsync(userId);
            return _context.EventsViewModel
                .Where(e => !e.OwnerEvents.Any(o => o.OwnerId == userId) && !e.UserEvents.Any(u => u.UserId == userId))
                .AsQueryable();

        }

        public bool IsUserInEvent(string userid, Guid eventid)
        {
            var user = _context.UserEvents.Any(u => 
            u.UserId == userid &&
            u.EventId == eventid);

            if (user)
                return true;
            else
                return false;
        }

        public bool IsUserAnOwnerOfEvent(string userid, Guid eventid)
        {
            var owner = _context.OwnerEvents.Any(u =>
                u.OwnerId == userid &&
                u.EventId == eventid);

            if (owner)
                return true;
            else
                return false;
        }
    }
}
