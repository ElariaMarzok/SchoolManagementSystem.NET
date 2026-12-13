namespace Mini_School.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        

        public ICollection<TeacherClasses> TeacherClasses { get; set; }


    }
}
