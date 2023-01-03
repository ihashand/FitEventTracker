namespace FitEventTracker.Models
{
    public class EventsViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public DateTime Date { get; set; }
        public bool IsPaid { get; set; }
    }
}