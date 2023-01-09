using FitEventTracker.Models;

namespace FitEventTracker.Services
{
    public interface IEventsService
    {
        public Task<List<EventsViewModel>> GetAllAsync();
        public Task<EventsViewModel> GetByIDAsync(Guid id);
        public Task AddAsync(EventsViewModel evnt);
        public Task DeleteAsync(Guid id);
        public Task UpdateAsync(Guid id, EventsViewModel newEvnt);
    }
}
