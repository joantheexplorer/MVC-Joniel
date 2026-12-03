using Microsoft.AspNetCore.Mvc;
using MVCJoniel.Models;
using MVCJoniel.ViewModels;

namespace MVCJoniel.Controllers
{
    public class StudentsController : Controller {

        private readonly IStudentStore _store;

        public StudentsController(IStudentStore store)
        => _store = store;

        public IActionResult Index()
            => View(_store.GetAll());

        public IActionResult Details(int id)
        {
            var student = _store.Find(id);
            if (student is null) return NotFound();
            return View(student);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentCreateVm input)
        {
            if (!ModelState.IsValid) return View(input);

            _store.Add(new Student {
                FirstName = input.FirstName, 
                LastName = input.LastName, 
                StudentNumber = input.StudentNumber,
                Email = input.Email
                // TODO: Add course 
                
            });
            return RedirectToAction(nameof(Index));
        }
    }
}
