namespace Mini_School.Models
{
    public class TeacherClasses
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int TeacherId { get; set; }

        public Class Class { get; set; } = null!;
        public Teacher Teacher { get; set; } = null!; 

    }
}
