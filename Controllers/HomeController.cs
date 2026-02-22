using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ToyStore_MVC.Models;

namespace ToyStore_MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Product1()
        {
            TempData["Name"] = "Duck";
            TempData["Price"] = "₺499";
            TempData["Image"] = "https://picsum.photos/800/600?random=1";
            return View();
        }
        public IActionResult Product2()
        {
            TempData["Name"] = "Duck";
            TempData["Price"] = "₺499";
            TempData["Image"] = "https://picsum.photos/800/600?random=1";
            return View();
        }
        public IActionResult Product3()
        {
            TempData["Name"] = "Duck";
            TempData["Price"] = "₺499";
            TempData["Image"] = "https://picsum.photos/800/600?random=1";
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
