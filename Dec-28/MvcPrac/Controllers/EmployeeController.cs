using Microsoft.AspNetCore.Mvc;
using MvcPrac.Models;

namespace MvcPrac.Controllers
{
    public class EmployeeController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Employee employee)
        {
            if (ModelState.IsValid)
            {
                return View("Details", employee);
            }

            return View(employee);
        }
    }
}