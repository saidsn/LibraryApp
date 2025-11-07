using LibrarySystem.Domain.Entities;
using LibrarySystem.Repository.Repositories.Implementations;
using LibrarySystem.Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Service.Services.Implementations
{
    public class LibraryService : ILibraryService
    {
        private LibraryRepository _libraryRepository;
        private int _count = 1;

        public LibraryService()
        {
            _libraryRepository = new LibraryRepository();
        }

        public Library Create(Library library)
        {
            library.Id = _count;

            _libraryRepository.Create(library);

            _count++;

            return library;
        }

        public void Delete(int id)
        {
            Library library = GetById(id);

            _libraryRepository.Delete(library);
        }

        public List<Library> GetAll()
        {
            return _libraryRepository.GetAll();
        }

        public Library GetById(int id)
        {
            Library library = _libraryRepository.Get(l => l.Id == id);

            if (library is null) return null;

            return library;
        }

        public List<Library> Search(string name)
        {
            return _libraryRepository.GetAll(l => l.Name.Trim().ToLower() == name.Trim().ToLower());
        }

        public Library Update(int id, Library library)
        {
            Library dbLibrary = GetById(id);

            if (dbLibrary is null) return null;

            library.Id = id;

            _libraryRepository.Update(library);

            return GetById(id);
        }
    }
}
