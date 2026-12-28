using Microsoft.AspNetCore.Mvc;

namespace MvcPrac.Controllers
{
    public class MovieController: Controller
    {
        public IActionResult Index()
        {
            ViewData["Movie Name"]="Interstellar";
            ViewData["Director"]="Christopher Nolan";
            ViewData["Genre"]="Science Fiction";
            ViewData["Duration"]="169 minutes";
            ViewData["ReleaseYear"]=2014;

            return View();
        }

        public IActionResult Recommendations()
        {
            List<string> movies=new List<string>()
            {
                "Inception",
                "The Dark Knight",
                "Tenet",
                "Oppenheimer",
                "The odessey"
            };
            ViewBag.Movies=movies;
            return View();
        }
    }

}