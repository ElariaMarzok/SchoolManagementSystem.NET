using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Mini_School.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Mini_School.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required , MaxLength(20)]
        public string StudentCode { get; set; }
        public string Name { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; } 

        [MaxLength(20)]
        public string ParentName { get; set; } = string.Empty;
        public string ParentNumber { get; set; }

        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;



        public int ClassId { get; set; }

        [ValidateNever]
        public Class? Class { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    }
}
