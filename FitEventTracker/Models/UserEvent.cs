using FitEventTracker.Areas.Identity.Data;

namespace FitEventTracker.Models
{
    /// <summary>
    /// Class used to define JOIN table of User and Event many to many relationship.
    /// Not really for use in views/controller
    /// </summary>
    public class UserEvent
    {
        public string UserId { get; set; }
        public FitEventTrackerUser User { get; set; }

        public Guid EventId { get; set; }
        public EventsViewModel Event { get; set; }
    }
}
