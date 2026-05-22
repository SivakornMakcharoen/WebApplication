using Microsoft.AspNetCore.Mvc;
using TeaOnlineNew.Data;

namespace TeaOnlineNew.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // หน้า Home
        public IActionResult Index()
        {
            return View();
        }

        // หน้า Menu
        public IActionResult Menu()
        {
            var products = _context.Products.ToList();

            return View(products);
        }
    }
}