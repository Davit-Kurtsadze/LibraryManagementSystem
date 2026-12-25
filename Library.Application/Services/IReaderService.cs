using Library.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.Services
{
    public interface IReaderService
    {
        void AddReader(Reader reader);
        List<Reader> GetAll();
        Reader GetByPersonalNumber(string pn);
    }
}
