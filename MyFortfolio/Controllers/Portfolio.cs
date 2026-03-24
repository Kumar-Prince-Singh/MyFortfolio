using Microsoft.AspNetCore.Mvc;
using MyFortfolio.Models;

namespace MyFortfolio.Controllers
{
    public class Portfolio : Controller
    {
        public IActionResult Index()
        {
            Profile profile = new Profile()
            {
                Name = "Prince Kumar",
                Subtitle = "Cloud Computing & Web Development Enthusiast",
                Description = "Passionate about cloud computing and web development, creating scalable cloud-based solutions and responsive web applications.",
                ProfileImage = "/images/profile.jpg"
            };
            return View(profile);
        }
        public IActionResult About()
        {
            return View();
        }

        // Skills Page
        public IActionResult Skills()
        {
            return View();
        }

        // Projects Page
        public IActionResult Projects()
        {
            return View();
        }

        // Contact Page
        public IActionResult Contact()
        {
            return View();
        }
    }
}
