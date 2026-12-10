using Microsoft.AspNetCore.Mvc;

namespace StudentRegistration.Mvc.Controllers
{
    public class CoursesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
