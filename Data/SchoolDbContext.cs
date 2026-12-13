using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Mini_School.Models;


namespace Mini_School.Data
{
    //public class SchoolDbContext : IdentityDbContext<ApplicationUser>
    //{
    //    public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)  { }
    public class SchoolDbContext(DbContextOptions<SchoolDbContext> options): IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Attendance> Attendances { get; set; }  
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<TeacherClasses> TeacherClasses { get; set; }






        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Student>().HasMany(s => s.Attendances).WithOne(a => a.Student).HasForeignKey(a => a.StudentId);
            builder.Entity<Class>().HasMany(c => c.Students).WithOne(s => s.Class).HasForeignKey(s => s.ClassId);
            builder.Entity<Grade>().HasMany(G => G.Classes).WithOne(C => C.Grade).HasForeignKey(G => G.GradeId);
            builder.Entity<Teacher>().HasMany(t => t.TeacherClasses).WithOne(tc => tc.Teacher).HasForeignKey(tc => tc.TeacherId);
            builder.Entity<Class>().HasMany(c => c.TeacherClasses).WithOne(tc => tc.Class).HasForeignKey(tc => tc.ClassId);

            builder.Entity<Student>().HasIndex(s => s.StudentCode).IsUnique();
            builder.Entity<Attendance>().HasIndex(a => new {a.StudentId , a.Date}).IsUnique();
            builder.Entity<TeacherClasses>()
                //بنمنع تكرار ان مدرس يتكرر تسجيله ف نفس الفصل 
                .HasIndex(tc => new {tc.TeacherId , tc.ClassId}).IsUnique();

            // احول ال enum ل string  علشان تتخزن في الداتا بيز ب اسماء مش ارقام 
            builder.Entity<Student>().Property(s => s.Gender).HasConversion<string>();
            builder.Entity<Attendance>().Property(a => a.Status).HasConversion<string>();

        }
       
    }
  

}