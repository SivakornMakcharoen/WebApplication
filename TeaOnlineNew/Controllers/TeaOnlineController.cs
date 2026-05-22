using Microsoft.AspNetCore.Mvc;

namespace TeaOnlineNew.Controllers
{
    public class TeaOnlineController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Menu()
        {
            return View();
        }

        public IActionResult Orders()
        {
            return View();
        }

        public IActionResult Promotion()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }
    }
}