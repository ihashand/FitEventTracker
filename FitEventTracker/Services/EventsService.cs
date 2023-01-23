using FitEventTracker.Areas.Identity.Data;
using FitEventTracker.Data;
using FitEventTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitEventTracker.Services
{
    public interface IEventsService
    {
        public Task<IQueryable<EventsViewModel>> GetAllEventsAsync();
        public Task<EventsViewModel> GetEventById(Guid eventId);
        public Task<IQueryable<FitEventTrackerUser>> GetEventUsers(Guid eventId);
        public Task<IQueryable<FitEventTrackerUser>> GetEventOwners(Guid eventId);
    }

    public class EventsService : IEventsService
    {
        private readonly FitEventTrackerDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EventsService(FitEventTrackerDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IQueryable<EventsViewModel>> GetAllEventsAsync()
        {
            return _context.EventsViewModel.AsQueryable();
        }

        public async Task<EventsViewModel> GetEventById(Guid id)
        {
            var evnt = await _context.EventsViewModel.SingleOrDefaultAsync(x => x.Id == id);

            if (evnt == null)
                throw new ArgumentNullException("GetUserByIDAsync(null) called");
            else
                return evnt;
        }

        public async Task<IQueryable<FitEventTrackerUser>> GetEventOwners(Guid eventId)
        {
            return _context.OwnerEvents
                .Include(oe => oe.Owner)
                .Where(oe => oe.EventId == eventId)
                .Select(oe => oe.Owner)
                .AsQueryable();
        }

        public async Task<IQueryable<FitEventTrackerUser>> GetEventUsers(Guid eventId)
        {
            return _context.UserEvents
                .Include(oe => oe.User)
                .Where(oe => oe.EventId == eventId)
                .Select(oe => oe.User)
                .AsQueryable();
        }
    }
}
