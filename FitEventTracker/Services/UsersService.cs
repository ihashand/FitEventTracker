using FitEventTracker.Areas.Identity.Data;
using FitEventTracker.Data;
using FitEventTracker.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FitEventTracker.Services
{
    public class UsersService : IUsersService
    {
        // Db context (for database access)
        private readonly FitEventTrackerDbContext _context;
        // Http data (data like logged user etc.)
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsersService(FitEventTrackerDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<FitEventTrackerUser>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<FitEventTrackerUser> GetByIDAsync(string Id)
        {
            var user = await _context.Users.SingleOrDefaultAsync(x => x.Id == Id);

            if (user == null)
                throw new ArgumentNullException("GetByIDAsync(null) called");
            else
                return user;
        }

        public async Task<FitEventTrackerUser> GetByUsernameAsync(string Username)
        {
            var user = await _context.Users.SingleOrDefaultAsync(x => x.UserName == Username);

            if (user == null)
                throw new ArgumentNullException("GetByUsernameAsync(null) called");
            else
                return user;
        }

        public Task<FitEventTrackerUser> GetCurrentLoggedInUserAsync()
        {
            var loggedUserId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userModel = GetByIDAsync(loggedUserId);

            if(userModel == null)
                throw new ArgumentNullException("GetByUsernameAsync(null) called");

            return userModel;
        }

        public Task<List<EventsViewModel>> GetUserEventsAsync()
        {
            throw new ArgumentNullException("GetByUsernameAsync(null) called");
        }
    }
}
