namespace EFC02.EventHub.Models
{
    public class Organizer
    {
        public int Id { get; set; }
        public string name { get; set; } = null!;
        public bool applicable { get; set; }
        public string companyName { get; set; } = null!;
        public int profileId { get; set; }
        public Profile OrganizerProfile { get; set; } = null!;
        public ICollection<Event> OrganizerEvents { get; set; } = new HashSet<Event>();
    }
}