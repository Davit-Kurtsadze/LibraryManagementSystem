using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string ISBN { get; set; }
        public int Year { get; set; }

        public string Category { get; set; }
        public string Author { get; set; }

        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
    }
}
