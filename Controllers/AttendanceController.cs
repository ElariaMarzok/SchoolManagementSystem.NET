using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mini_School.Interfaces;
using Mini_School.Models;
using Mini_School.Models.Enums;
using Mini_School.ViewModels;


namespace Mini_School.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class AttendanceController : Controller
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IClassRepository _classRepository;
        private readonly IStudentRepository _studentRepository;

        public AttendanceController( IAttendanceRepository  attendanceRepository , IGradeRepository gradeRepository , IClassRepository classRepository , IStudentRepository studentRepository)
        {
            _attendanceRepository = attendanceRepository;
            _gradeRepository = gradeRepository;
            _classRepository = classRepository;
            _studentRepository = studentRepository;
        }


        public IActionResult Index()
        {
            //هنا بنطلب كل الـ Grades من قاعدة البيانات
            ViewBag.Grades = _gradeRepository.GetAll();

            return View();
        }





        //بتستقبل رقم الgrade 
        [HttpGet]
        public IActionResult GetClassesByGrade(int gradeId)
        {
            var classes = _classRepository.GetByGradeId(gradeId);
            //برجع البيانات بصيغه جيسون علشان جافا اسكريبت تعرف تقراها 
            return Json(classes.Select(c => new
            {
                id = c.Id,
                name = c.Name
            }));

        }


        [HttpGet]
        public IActionResult GetStudentsByClass(int classId, DateOnly date)
        {
            var students = _studentRepository.GetByClassId(classId).ToList();

            var attendanceRecords = _attendanceRepository.GetAll()
                .Where(a => a.Date == date)
                .ToList();

            var result = students.Select(s =>
            {
                var record = attendanceRecords
                    .FirstOrDefault(a => a.StudentId == s.Id);

                return new
                {
                    id = s.Id,
                    name = s.Name,
                    status = record?.Status.ToString() ?? ""
                };
            });

            return Json(result);
        }



        [HttpPost]
        //دي حماية بتتأكد إن طلب الـ POST جاي من الفورم الموثوق داخل التطبيق
        [ValidateAntiForgeryToken]
        //بنستقبل مجموعه من ال تواريخ والطلاب والفصول علشان كده استخدمنا viewmodel not model
        public IActionResult Save(AttendanceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            foreach (var student in model.Students)
            {
                //بندور في قاعدة البيانات عن سجل لنفس الطالب في نفس التاريخ.
                var existingAttendance = _attendanceRepository.GetAll()
                    .FirstOrDefault(a =>
                        a.StudentId == student.StudentId &&
                        a.Date == model.Date);

                if (existingAttendance == null)
                {
                    var attendance = new Attendance
                    {
                        StudentId = student.StudentId,
                        Date = model.Date,
                        Status = student.Status!.Value
                    };

                    _attendanceRepository.Add(attendance);
                }
                else
                {
                    existingAttendance.Status = student.Status!.Value;

                    _attendanceRepository.Update(existingAttendance);
                }
            }

            TempData["Success"] = "Attendance saved successfully.";

            return RedirectToAction("Index");
        }




        [HttpGet]
        public IActionResult History(int? studentId)
        {
            // Get all students for the dropdown
            ViewBag.Students = _studentRepository.GetAll();

            // Remember selected student
            ViewBag.SelectedStudentId = studentId;

            // If no student is selected, return an empty list
            if (studentId == null)
            {
                return View(new List<Attendance>());
            }

            // Get attendance records for selected stude
            // nt
            var records = _attendanceRepository.GetAll()
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.Date)
                .ToList();

            return View(records);
        }



    }
}
