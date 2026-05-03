using Microsoft.AspNetCore.Mvc;
using StudentRegister.Models;
using StudentRegister.Services;

namespace StudentRegister.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService studentService;

        public StudentsController(IStudentService studentService)
        {
            this.studentService = studentService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = studentService.GetAll();

            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            studentService.Add(student);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Student? student = studentService.GetById(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpGet]
        public IActionResult SearchById()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SearchById(int id)
        {
            Student? student = studentService.GetById(id);

            if (student == null)
            {
                ViewBag.Message = "Студента з таким ID не знайдено";
                return View();
            }

            return View(student);
        }

        [HttpGet]
        public IActionResult SearchByAge()
        {
            return View(new List<Student>());
        }

        [HttpPost]
        public IActionResult SearchByAge(int age)
        {
            List<Student> students = studentService.GetByAge(age);

            ViewBag.Age = age;

            if (students.Count == 0)
            {
                ViewBag.Message = "Студентів з таким віком не знайдено";
            }

            return View(students);
        }
    }
}