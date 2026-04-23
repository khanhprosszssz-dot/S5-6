using Example.Models.Repository;
using Example.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Example.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository repo;

        public StudentController(IStudentRepository repo)
        {
            this.repo = repo;
        }

        public IActionResult GetAll()
        {
            return View(repo.GetAll());
        }

        public IActionResult GetStudentById(int id)
        {
            var s = repo.GetById(id);
            if (s == null) return View("NotFound");
            return View(s);
        }

        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddStudent(VMStudent model)
        {
            if (!ModelState.IsValid) return View(model);

            repo.Add(model);
            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult EditStudentById(int id)
        {
            var s = repo.GetById(id);
            if (s == null) return View("NotFound");
            return View(s);
        }

        [HttpPost]
        public IActionResult EditStudentById(int id, VMStudent model)
        {
            if (!ModelState.IsValid) return View(model);

            repo.Update(id, model);
            return RedirectToAction("GetAll");
        }

        public IActionResult DelStudentById(int id)
        {
            repo.Delete(id);
            return RedirectToAction("GetAll");
        }
    }
}