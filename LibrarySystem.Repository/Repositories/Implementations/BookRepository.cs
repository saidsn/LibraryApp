using LibrarySystem.Domain.Entities;
using LibrarySystem.Repository.Data;
using LibrarySystem.Repository.Exceptions;
using LibrarySystem.Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Repository.Repositories.Implementations
{
    public class BookRepository : IRepository<Book>
    {
        public void Create(Book data)
        {
            try
            {
                if (data is null) throw new NotFoundException("Book Not Found");

                AppDbContext<Book>.datas.Add(data);
   
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Delete(Book data)
        {
            throw new NotImplementedException();
        }

        public Book Get(Predicate<Book> predicate)
        {
            throw new NotImplementedException();
        }

        public List<Book> GetAll(Predicate<Book> predicate)
        {
            throw new NotImplementedException();
        }

        public void Update(Book data)
        {
            throw new NotImplementedException();
        }
    }
}
