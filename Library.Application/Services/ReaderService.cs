using Library.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.Services
{
    public class ReaderService : IReaderService
    {
        private List<Reader> _readers = new List<Reader>();

        public void AddReader(Reader reader)
        {
            if (string.IsNullOrWhiteSpace(reader.FirstName))
                throw new Exception("სახელი სავალდებულოა");

            if (_readers.Any(r => r.PersonalNumber == reader.PersonalNumber))
                throw new Exception("პირადი ნომერი უნდა იყოს უნიკალური");

            if (!reader.Email.Contains("@"))
                throw new Exception("არასწორი email ფორმატი");

            reader.Status = "Active";
            reader.RegistrationDate = DateTime.Now;

            _readers.Add(reader);
        }

        public List<Reader> GetAll()
        {
            return _readers;
        }

        public Reader GetByPersonalNumber(string pn)
        {
            return _readers.FirstOrDefault(r => r.PersonalNumber == pn);
        }
    }
}
