using Mini_School.Data;
using Mini_School.Interfaces;
using Mini_School.Models;

namespace Mini_School.Repositories
{
    public class GradeRepository : GenaricRepositories<Grade> , IGradeRepository
    {
        public GradeRepository(SchoolDbContext context) : base(context)
        {
        }
    }
}
