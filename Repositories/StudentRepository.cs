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
    }
}
