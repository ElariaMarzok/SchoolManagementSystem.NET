using System.ComponentModel.DataAnnotations;
using Mini_School.Models.Enums;

namespace Mini_School.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public DateOnly Date {  get; set; }

        [Required ]
        public AttendanceStatus Status { get; set; }  
    }
}
