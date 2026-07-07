using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC02.EventHub.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public Tier tier { get; set; }
        public int AttendeeId { get; set; }
        public Attendee attendee { get; set; }
        public int creditCardNumber { get; set; }
        public DateTime IssuedAt { get; set; }


    }
}
