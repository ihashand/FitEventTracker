using FitEventTracker.Data;
using FitEventTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitEventTracker.Services
{
    public class EventsService : IEventsService
    {
        private readonly FitEventTrackerDbContext _context;

        public EventsService(FitEventTrackerDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(EventsViewModel evnt)
        {
            if (evnt == null)
                throw new ArgumentNullException("AddAsync(null) called");

            await _context.EventsViewModel.AddAsync(evnt);
            await _context.SaveChangesAsync();
        }

        public async Task<List<EventsViewModel>> GetAllAsync()
        {
            return await _context.EventsViewModel.ToListAsync();
        }

        public async Task<EventsViewModel> GetByIDAsync(Guid id)
        {
            var evnt = await _context.EventsViewModel.SingleOrDefaultAsync(x => x.Id == id);

            if (evnt == null)
                throw new ArgumentNullException("GetByIDAsync(null) called");
            else
                return evnt;
        }

        public async Task DeleteAsync(Guid id)
        {
            var evnt = await GetByIDAsync(id);

            if (evnt != null)
            {
                _context.Remove(evnt);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentNullException("DeleteByIDAsync(null) called");
            }
        }

        public async Task UpdateAsync(Guid id, EventsViewModel newEvnt)
        {
            var evnt = await GetByIDAsync(id);

            if (evnt == null)
            {
                return;
            }
            else
            {
                _context.Entry(evnt).CurrentValues.SetValues(newEvnt);
                await _context.SaveChangesAsync();
            }
        }
    }
}
