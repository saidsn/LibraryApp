using LibrarySystem.Domain.Entities;
using LibrarySystem.Repository.Data;
using LibrarySystem.Repository.Exceptions;
using LibrarySystem.Repository.Repositories.Interfaces;

namespace LibrarySystem.Repository.Repositories.Implementations
{
    public class LibraryRepository : IRepository<Library>
    {
        public void Create(Library data)
        {
            try
            {
                if (data == null) throw new NotFoundException("Data not found!");

                AppDbContext<Library>.datas.Add(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Delete(Library data)
        {
            AppDbContext<Library>.datas.Remove(data);
        }

        public Library Get(Predicate<Library> predicate)
        {
            return predicate != null ? AppDbContext<Library>.datas.Find(predicate) : null;
        }

        public List<Library> GetAll(Predicate<Library> predicate = null)
        {
            return predicate != null ? AppDbContext<Library>.datas.FindAll(predicate) : AppDbContext<Library>.datas;
        }

        public void Update(Library data)
        {
            Library dbLibrary = Get(l => l.Id == data.Id);

            if (dbLibrary == null) return;

            if (!string.IsNullOrEmpty(data.Name))
            {
                dbLibrary.Name = data.Name;
            }

            if (data.SeatCount > 0)
            {
                dbLibrary.SeatCount = data.SeatCount;
            }
        }
    }
}
