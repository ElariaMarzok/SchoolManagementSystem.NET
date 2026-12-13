using Microsoft.EntityFrameworkCore;
using Mini_School.Data;
using Mini_School.Interfaces;

namespace Mini_School.Repositories
{
    public class GenaricRepositories<T> : IGenaricRepo<T> where T : class
    {
        private protected readonly SchoolDbContext _context;
        public GenaricRepositories(SchoolDbContext context)
        {
            _context = context;
        }
        public IEnumerable<T> GetAll()
            => _context.Set<T>().ToList();

        public T? Get(int id)
            => _context.Set<T>().Find(id);
        public int Add(T item)
        {
            _context.Set<T>().Add(item);
            return _context.SaveChanges();
        }

        public int Delete(T item)
        {
            _context.Set<T>().Remove(item);
            return _context.SaveChanges();
        }

        public int Update(T item)
        {
            _context.Set<T>().Update(item);
            return _context.SaveChanges();    
        }
        

    }
}
