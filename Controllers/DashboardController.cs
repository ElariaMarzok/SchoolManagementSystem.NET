
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_School.Interfaces;
using Mini_School.Models.Enums;
using Mini_School.ViewModels;

namespace Mini_School.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;
        private readonly IAttendanceRepository _attendanceRepository;

        public DashboardController(
            IStudentRepository studentRepository,
            IClassRepository classRepository,
            IAttendanceRepository attendanceRepository)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
            _attendanceRepository = attendanceRepository;
        }


        public IActionResult Index()
        {
            var model = new DashboardViewModel();

            // Total Students
            model.TotalStudents = _studentRepository.GetAll().Count();

            // Total Classes
            model.TotalClasses = _classRepository.GetAll().Count();

            // Get Today's Date
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Get Today's Attendance Records
            var todayRecords = _attendanceRepository.GetAll()
                .Where(a => a.Date == today)
                .ToList();

            // Today's Attendance
            model.TodayAttendance = todayRecords
                .Count(a => a.Status == AttendanceStatus.Present);

            // Today's Absence
            model.TodayAbsence = todayRecords
                .Count(a => a.Status == AttendanceStatus.Absent);


            // Get Last 7 Days Attendance
            //Enumerable.Range(0, 7) بتنشئ أرقام من 0 إلى 6
            //- Select بتحوّل كل رقم لتاريخ.
            //-AddDays(-6 + i) بتحسب التاريخ بالنسبة لليوم الحالي
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => today.AddDays(-6 + i))
                .ToList();

            var last7DaysRecords = _attendanceRepository.GetAll()
             .Where(a => a.Date >= last7Days.First()
             && a.Date <= last7Days.Last())
            .ToList();

            foreach (var date in last7Days)
            {
                var dailyRecords = last7DaysRecords
                    .Where(a => a.Date == date)
                    .ToList();

                model.Last7DaysAttendance.Add(new AttendanceChartViewModel
                {
                    Date = date,

                    Present = dailyRecords.Count(a =>
                        a.Status == AttendanceStatus.Present),

                    Absent = dailyRecords.Count(a =>
                        a.Status == AttendanceStatus.Absent),

                    Late = dailyRecords.Count(a =>
                        a.Status == AttendanceStatus.Late)
                });
            }


            return View(model);
        }

    }
}
