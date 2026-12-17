
using Mini_School.Models.Enums;

namespace Mini_School.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }

        public int TotalClasses { get; set; }

        public int TodayAttendance { get; set; }

        public int TodayAbsence { get; set; }

        public List<AttendanceChartViewModel> Last7DaysAttendance { get; set; } = new();
    }

    //data about only one day 
    public class AttendanceChartViewModel
    {
        public DateOnly Date { get; set; }

        public int Present { get; set; }

        public int Absent { get; set; }

        public int Late { get; set; }
    }
}
