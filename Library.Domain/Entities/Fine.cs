using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Fine
    {
        public int Id { get; set; }

        public int ReaderId { get; set; }
        public Reader Reader { get; set; }

        public decimal Amount { get; set; }

        public bool IsPaid { get; set; }
    }
}
