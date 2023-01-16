using FitEventTracker.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitEventTracker.Models
{
    public class EventsViewModel
    {
        public EventsViewModel()
        {
            UserEvents = new List<UserEvent>();
            OwnerEvents = new List<OwnerEvent>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public DateTime Date { get; set; }
        public bool IsPaid { get; set; }

        // Event user's
        public virtual ICollection<UserEvent> UserEvents { get; set; }

        // Event owner's
        public virtual ICollection<OwnerEvent> OwnerEvents { get; set; }
    }
}