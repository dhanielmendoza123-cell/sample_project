using Microsoft.AspNetCore.Mvc;

namespace BulkyWeb.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
