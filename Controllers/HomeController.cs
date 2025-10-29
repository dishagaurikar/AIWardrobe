using Microsoft.AspNetCore.Mvc;

namespace AIWardrobeMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
