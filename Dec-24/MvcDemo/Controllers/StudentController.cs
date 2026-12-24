using Microsoft.AspNetCore.Mvc;

namespace MvcDemo.Controllers
{
    public class StudentController : Controller
    {
        // public string Index()
        // {
        //     return "This is an index page";
        // }
        // public string FirstName()
        // {
        //     return "Mythri";
        // }
        // public string LastName()
        // {
        //     return "Mutyapu";
        // }    
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult FirstName()
        {
            return View();
        }
    }
}