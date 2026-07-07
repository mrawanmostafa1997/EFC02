using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC02.EventHub.Models
{
    public class Attendee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public int AddressId { get; set; } 
        public Address HomeAddress { get; set; }
        public ICollection<Registration> Registrations { get; set; } = new HashSet<Registration>();



    }
}
