using System.ComponentModel.DataAnnotations;

namespace Mini_School.Models
{
    public class Grade
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public ICollection<Class> Classes { get; set; } = new List<Class>();
        

    }
}
