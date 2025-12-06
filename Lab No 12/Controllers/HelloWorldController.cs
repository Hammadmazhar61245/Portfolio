using Microsoft.AspNetCore.Mvc;

namespace Lab_No_12.Controllers
{
    public class HelloWorldController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
