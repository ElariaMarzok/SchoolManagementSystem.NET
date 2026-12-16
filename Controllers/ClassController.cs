using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Mini_School.Interfaces;
using Mini_School.Models;
using Mini_School.Repositories;
using System.Runtime.CompilerServices;

namespace Mini_School.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClassController : Controller
    {
        private readonly IClassRepository _classRepository;
        private readonly IGradeRepository _gradeRepository;
        public ClassController(IClassRepository classRepository , IGradeRepository gradeRepository)
        {
            _classRepository = classRepository;
            _gradeRepository = gradeRepository;
        }

        public IActionResult Index()
        {
            var Classes = _classRepository.GetAllWithGrade();
            return View(Classes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Grades = new SelectList(
                _gradeRepository.GetAll(),
                "Id",
                "Name"
             );
            return View();
        }

        [HttpPost]
        
        public IActionResult Create(Class classItem)
        {
            if(ModelState.IsValid)
            { 
            _classRepository.Add(classItem);
            return RedirectToAction(nameof(Index));
            }

         ViewBag.Grades = new SelectList(
             _gradeRepository.GetAll(),
             "Id",
             "Name",
             classItem.GradeId
             );
          return View(classItem);
        }




        [HttpGet]
        public IActionResult Delete(int id)
        {
            var classItem = _classRepository.Get(id);
            return View(classItem);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var classItem = _classRepository.Get(id);
            _classRepository.Delete(classItem);
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Update(int id)
        {
            var classItem = _classRepository.Get(id);

            ViewBag.Grades = new SelectList(
                _gradeRepository.GetAll(),
                "Id",
                "Name",
                classItem.GradeId
                );
            return View(classItem);
        }

        [HttpPost]
        public IActionResult Update(Class classItem)
        {
            if(ModelState.IsValid && classItem != null)
            {
                _classRepository.Update(classItem);
                return RedirectToAction(nameof(Index));
            }
            return View(classItem);
        }


    }
}
