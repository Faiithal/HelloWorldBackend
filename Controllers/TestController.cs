using Microsoft.AspNetCore.Mvc;

namespace HelloWorldBackend.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            Console.WriteLine("Test message");
            return Views();
        }
    }
}
