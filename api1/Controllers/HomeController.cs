using Microsoft.AspNetCore.Mvc;

namespace api1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
