using FitEventTracker.Areas.Identity.Data;
using FitEventTracker.Models;

namespace FitEventTracker.Services
{
    public interface IUsersService
    {
        public Task<List<FitEventTrackerUser>> GetAllAsync();
        public Task<FitEventTrackerUser> GetByIDAsync(string Id);
        public Task<FitEventTrackerUser> GetByUsernameAsync(string Nickname);
        public Task<FitEventTrackerUser> GetCurrentLoggedInUserAsync();
        public Task<List<EventsViewModel>> GetUserEventsAsync();
    }
}
