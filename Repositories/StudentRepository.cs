using Mini_School.Data;
using Mini_School.Interfaces;
using Mini_School.Models;

namespace Mini_School.Repositories
{
    public class StudentRepository : GenaricRepositories<Student> , IStudentRepository
    {
        public StudentRepository(SchoolDbContext context) : base(context) 
        { 

        }

        //بتاخد رقم الفصل وبترجع الطلاب الي ف الفصل ده 
        public IEnumerable<Student> GetByClassId(int classId)
        {
            return _context.Students
                .Where(s => s.Id == classId)
                .ToList();
        }
    }
}
