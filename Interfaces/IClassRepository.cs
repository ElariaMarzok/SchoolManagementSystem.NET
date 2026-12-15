using Mini_School.Models;

namespace Mini_School.Interfaces
{
    public interface IClassRepository : IGenaricRepo<Class>
    {
        IEnumerable<Class> GetAllWithGrade();
        //get all grade and return this class that has the id grade
        IEnumerable<Class> GetByGradeId(int gradeId);
    }
}
