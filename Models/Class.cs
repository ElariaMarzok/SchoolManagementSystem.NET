using System.ComponentModel.DataAnnotations;

namespace Mini_School.Models
{
    public class Class
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public int GradeId { get; set; }
        public Grade Grade { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>(); 
        public ICollection<TeacherClasses> TeacherClasses { get; set; }
 


    }
}
