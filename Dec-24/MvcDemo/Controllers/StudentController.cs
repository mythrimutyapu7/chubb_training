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

            // ViewData["Name"]="Mythri";
            // ViewData["Age"]=19;
            // ViewData["Course"]="CSE";
            // ViewData["Marks"]=90;

            List<string> students=new List<string>()
            {
                "Rahul",
                "Priya",
                "Rahul",
                "Priya"
            };
            ViewData["Students"]=students;
            return View();


        }
        public IActionResult FirstName()
        {
            return View();
        }
    }
}