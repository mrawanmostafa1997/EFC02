namespace EFC02.EventHub.Models
{
    public class Profile
    {
        public int Id { get; set; }
        public string bio { get; set; } = null!;
        public string link { get; set; } = null!;
        public string logo { get; set; } = null!;

        public int organizerId { get; set; }
        public Organizer ProfileOrganizer { get; set; } = null!;
    }
}