using FitEventTracker.Areas.Identity.Data;

namespace FitEventTracker.Models
{
    /// <summary>
    /// Class used to define JOIN table of Owner and Event many to many relationship.
    /// Do not use is as a model
    /// </summary>
    public class OwnerEvent
    {
        public string OwnerId { get; set; }
        public FitEventTrackerUser Owner { get; set; }

        public Guid EventId { get; set; }
        public EventsViewModel Event { get; set; }
    }
}
