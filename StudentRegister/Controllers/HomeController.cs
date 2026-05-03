using Microsoft.AspNetCore.Mvc;

namespace StudentRegister.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}