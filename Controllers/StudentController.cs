using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mini_School.Interfaces;
using Mini_School.Models;
using Mini_School.Models.Enums;

namespace Mini_School.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IClassRepository _classRepository;

        public StudentController(IStudentRepository studentRepository , IGradeRepository gradeRepository, IClassRepository classRepository)
        {
            _studentRepository = studentRepository;
            _gradeRepository = gradeRepository;
            _classRepository = classRepository;
        }

        public IActionResult Index(string Name, string StudentCode , string ParentName)
        {
            // Keep the search inputs 
            ViewData["CurrentName"] = Name;
            ViewData["CurrentCode"] = StudentCode;
            ViewData["CurrentParent"] = ParentName;

            // Start with an IQueryable to build the query dynamically
            var students = _studentRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(Name))
            {
                students = students.Where(s => s.Name.Contains(Name));
            }

            if (!string.IsNullOrWhiteSpace(StudentCode))
            {
                students = students.Where(s => s.StudentCode.Contains(StudentCode));
            }

            if (!string.IsNullOrWhiteSpace(ParentName))
            {
                students = students.Where(s => s.ParentName.Contains(ParentName));
            }

            return View(students.ToList());
        

        //var Students = _studentRepository.GetAll();
        //    return View(Students);
        }



        [HttpGet]
        public IActionResult Delete(int id)
        {
           var Student = _studentRepository.Get(id);
            return View(Student);

        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var Student = _studentRepository.Get(id);
            _studentRepository.Delete(Student);
            return RedirectToAction(nameof(Index));

        }




        private void LoadGrades(int? selectedGradeId = null)
        {
            ViewBag.Grades = new SelectList(
                _gradeRepository.GetAll(),
                "Id",
                "Name",
                selectedGradeId
            );
        }



        [HttpGet]
        public IActionResult Create()
        {
            LoadGrades();
            ViewBag.Genders = new SelectList(
                Enum.GetValues<Gender>()
            );

            return View();
        }


        [HttpPost]
        public IActionResult Create(Student student , int gradeId)
        {
            // نتأكد إن الـ Class المختارة تابعة للـ Grade المختارة
            var validClass = _classRepository
                .GetByGradeId(gradeId)
                .Any(c => c.Id == student.ClassId);

            if (!validClass)
            {
                ModelState.AddModelError(
                    "ClassId",
                    "Please select a valid class for the selected grade."
                    );
            }



            if (ModelState.IsValid)
            {
                _studentRepository.Add(student);
                return RedirectToAction(nameof(Index));
            }

            LoadGrades(gradeId);

            ViewBag.Classes = new SelectList(
                _classRepository.GetByGradeId(gradeId),
                "Id",
                "Name",
                student.ClassId
            );

            ViewBag.Genders = new SelectList(
                Enum.GetValues<Gender>(),
                student.Gender
            );


            return View(student);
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
        public IActionResult Update(int id)
        {
            var student = _studentRepository.Get(id);

            if (student == null)
            {
                return NotFound();
            }

            // نجيب الـ Class الحالية للطالب
            var classItem = _classRepository.Get(student.ClassId);

            if (classItem == null)
            {
                return NotFound();
            }

            // نجيب الـ Grade التابعة للـ Class الحالية
            int gradeId = classItem.GradeId;

            LoadStudentDropdowns(gradeId, student.ClassId, student.Gender);

            //return View(student);
            return PartialView("_UpdateStudentPartial", student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(Student student, int gradeId)
        {
            // نتأكد إن الـ Class المختارة تابعة للـ Grade المختارة
            var validClass = _classRepository
                .GetByGradeId(gradeId)
                .Any(c => c.Id == student.ClassId);

            if (!validClass)
            {
                ModelState.AddModelError(
                    "ClassId",
                    "Please select a valid class for the selected grade."
                );
            }

            if (ModelState.IsValid)
            {
                _studentRepository.Update(student);

                //return RedirectToAction(nameof(Index));
                return Json(new { success = true });
            }

            LoadStudentDropdowns(gradeId, student.ClassId , student.Gender);

            //return View(student);
            return PartialView("_UpdateStudentPartial", student);
        }

        private void LoadStudentDropdowns(
            int? selectedGradeId = null,
            int? selectedClassId = null,
             Gender? selectedGender = null)
        {

            ViewBag.Grades = new SelectList(
                _gradeRepository.GetAll(),
                "Id",
                "Name",
                selectedGradeId
            );

            if (selectedGradeId.HasValue)
            {
                ViewBag.Classes = new SelectList(
                    _classRepository.GetByGradeId(selectedGradeId.Value),
                    "Id",
                    "Name",
                    selectedClassId
                );
            }
            else
            {
                ViewBag.Classes = new SelectList(
                    Enumerable.Empty<Class>(),
                    "Id",
                    "Name"
                );
            }

            // Load Gender options
            ViewBag.Genders = new SelectList(
                Enum.GetValues<Gender>(),
                selectedGender
            );
        }

    }
}
