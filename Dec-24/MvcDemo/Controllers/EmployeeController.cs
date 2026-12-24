using Microsoft.AspNetCore.Mvc;

namespace MvcDemo.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Department()
        {
            return View();
        }
        public IActionResult Salary()
        {
            return View();
        }
      
    }
}