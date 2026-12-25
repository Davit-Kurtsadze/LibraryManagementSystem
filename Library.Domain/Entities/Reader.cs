using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Reader
    {
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string PersonalNumber { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; }

        public DateTime RegistrationDate { get; set; }

        public string Status { get; set; } // Active, Blocked, Cancelled
    }
}
