using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC02.EventHub.Models
{
    public class Registration
    {
        public int AttendeeId { get; set; }

        public int EventId { get; set; }
        public Attendee Attendee { get; set; } = default!;
        public Event Event { get; set; } = default!;

    }
}
