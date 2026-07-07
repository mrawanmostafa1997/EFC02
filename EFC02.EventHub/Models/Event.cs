using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC02.EventHub.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxNoOfAttendees { get; set; }
        public int OrganizerId { get; set; }
        public Organizer EventOrganizer { get; set; }
        public ICollection<Session> EventSessions { get; set; } = new HashSet<Session>();
        public ICollection<Registration> Registrations { get; set; } = new HashSet<Registration>();

    }
}
