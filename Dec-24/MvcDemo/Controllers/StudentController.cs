// using Microsoft.AspNetCore.Mvc;
// using MvcDemo.Models;

// namespace MvcDemo.Controllers
// {
//     public class StudentController : Controller
//     {
//         // public string Index()
//         // {
//         //     return "This is an index page";
//         // }
//         // public string FirstName()
//         // {
//         //     return "Mythri";
//         // }
//         // public string LastName()
//         // {
//         //     return "Mutyapu";
//         // }    
//         public IActionResult Index()
//         {

//             // ViewData["Name"]="Mythri";
//             // ViewData["Age"]=19;
//             // ViewData["Course"]="CSE";
//             // ViewData["Marks"]=90;




//             // List<string> students=new List<string>()
//             // {
//             //     "Rahul",
//             //     "Priya",
//             //     "Rahul",
//             //     "Priya"
//             // };
//             // ViewBag.Students=students;
//             // ViewData["Students"]=students;





//             // ViewBag.Name="Mythri";
//             // ViewBag.Age=19;
//             // ViewBag.Course="CSE";
//             // ViewBag.Marks=90;
//             // return View();





//             // ViewData["Name"] = "Mythri";
//             // ViewBag.Course = "C#";
//             // TempData["Message"] = "Student registered successfully";
//             // return RedirectToAction("Details");




//             Student student=new Student
//             {
//                 Id=101,
//                 Name="Mythri",
//                 Course="CSE",
//                 Marks=90
//             };
//             return View(student);
//         }

//     public IActionResult Details()
//         {
//             return View();
//         }
    
//         public IActionResult FirstName()
//         {
//             return View();
//         }
//     }
// }
















using Microsoft.AspNetCore.Mvc;
using MvcDemo.Models;

namespace MvcDemo.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            Student student = new Student
            {
                Id = 101,
                Name = "Mythri",
                Course = "CSE",
                Marks = 90
            };

            return View(student);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            return View("Details", student);
        }
    }
}