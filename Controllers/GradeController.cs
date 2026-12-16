using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_School.Interfaces;
using Mini_School.Models;

namespace Mini_School.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GradeController : Controller
    {
       // private readonly IGenaricRepo<Grade> _genaricRepo;
        private readonly IGradeRepository _gradeRepo;
       // public GradeController(IGenaricRepo<Grade> genaricRepo)
        public GradeController(IGradeRepository gradeRepo)
        {
            _gradeRepo = gradeRepo;
        }



        public IActionResult Index()
        {
            var grade = _gradeRepo.GetAll(); 
            return View(grade);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        

        [HttpPost]
        public IActionResult Create(Grade grade)
        {
            if(ModelState.IsValid)
            {
                _gradeRepo.Add(grade);
                return RedirectToAction(nameof(Index));
                
            }
            return View(grade);
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var grade = _gradeRepo.Get(id);
            if (grade == null)
                return NotFound();
            return View(grade);
        }

        [HttpPost]
        public IActionResult Update(Grade grade)
        {
            if(ModelState.IsValid && grade != null)
            {
                try
                {
                    _gradeRepo.Update(grade);
                    return RedirectToAction(nameof(Index));
                }
                catch(Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }
            return View(grade);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var grade = _gradeRepo.Get(id);
            if (grade == null)
                return NotFound();
            return View(grade);
        }


        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var grade = _gradeRepo.Get(id);

            if (grade == null) 
            return NotFound();

            _gradeRepo.Delete(grade);

            return RedirectToAction(nameof(Index));

           
        }


    }
}
