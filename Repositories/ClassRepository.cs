using Microsoft.EntityFrameworkCore;
using Mini_School.Data;
using Mini_School.Interfaces;
using Mini_School.Models;

namespace Mini_School.Repositories
{
    public class ClassRepository : GenaricRepositories<Class> , IClassRepository

    {
        public ClassRepository(SchoolDbContext context) : base(context)
        {
         
        }

        public IEnumerable<Class> GetAllWithGrade()
        {
            //بجيب بيانات الكلاس ومعاه اجيب بيانات ال جراد
            return _context.Classes
                .Include(c => c.Grade)
                .ToList();
        }

        public IEnumerable<Class> GetByGradeId(int gradeId)
        {
            //بترجع الكلاس الي جوا جراد معينه
            return _context.Classes
                .Where(c => c.GradeId == gradeId)
                .ToList();
        }
    }
}
