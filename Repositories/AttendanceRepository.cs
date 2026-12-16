using Mini_School.Models;
using Mini_School.Interfaces;
using Mini_School.Data;

namespace Mini_School.Repositories
{
    public class AttendanceRepository : GenaricRepositories<Attendance> , IAttendanceRepository
    {
        public AttendanceRepository(SchoolDbContext context) : base(context)
        { 
        }


    }
}
