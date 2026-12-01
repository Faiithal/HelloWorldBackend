using Microsoft.AspNetCore.Mvc;

namespace HelloWorldBackend.Models
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
