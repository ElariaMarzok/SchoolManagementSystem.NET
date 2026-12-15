using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Mini_School.Models
{
    public class Class
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public int GradeId { get; set; }

        //هي فقط بتمنع الـ Validation من فحص الـ Navigation Property.
        [ValidateNever]
        public Grade? Grade { get; set; }


        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<TeacherClasses> TeacherClasses { get; set; } = new List<TeacherClasses>();
 


    }
}
