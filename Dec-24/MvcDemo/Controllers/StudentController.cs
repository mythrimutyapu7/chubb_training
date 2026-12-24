using Microsoft.AspNetCore.Mvc;

namespace MvcDemo.Controllers
{
    public class StudentController : Controller
    {
        public string Index()
        {
            return "This is an index page";
        }
        public string FirstName()
        {
            return "Mythri";
        }
        public string LastName()
        {
            return "Mutyapu";
        }    
    }
}