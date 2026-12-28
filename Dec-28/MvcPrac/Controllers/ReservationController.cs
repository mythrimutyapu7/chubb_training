using Microsoft.AspNetCore.Mvc;

namespace MvcPrac.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Book()
        {
            TempData["Message"] = "Hotel booked successfully!";
            ViewData["HotelName"] = "Taj Krishna";
            ViewBag.RoomType = "Deluxe";

            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            TempData.Keep("Message");

            return View();
        }
    }
}