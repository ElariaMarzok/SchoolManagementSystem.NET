using Mini_School.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Mini_School.ViewModels
{
    public class AttendanceViewModel
    {
        [Required]
        public DateOnly Date { get; set; }

        public int ClassId { get; set; }

        public List<StudentAttendanceViewModel> Students { get; set; } = new();
    }

    public class StudentAttendanceViewModel
    {
        public int StudentId { get; set; }

        [Required]
        public AttendanceStatus? Status { get; set; }
    }
} 


