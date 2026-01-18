using Microsoft.AspNetCore.Mvc;
using BuyukEsnaf.Data;
using BuyukEsnaf.Entities;

namespace BuyukEsnaf.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
