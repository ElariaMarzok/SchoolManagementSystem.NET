using Mini_School.Models;

namespace Mini_School.Interfaces
{
    public interface IStudentRepository : IGenaricRepo<Student>
    {
        //bring the student who at this class
        IEnumerable<Student> GetByClassId(int classId);

        //for Report 
        IEnumerable<Student> GetAllWithClassAndGrade();
    }
}
