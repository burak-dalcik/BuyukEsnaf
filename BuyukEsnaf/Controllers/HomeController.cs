using System.Diagnostics;
using BuyukEsnaf.Models;
using BuyukEsnaf.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyukEsnaf.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                ToplamMusteri = await _context.Musteriler.CountAsync(),
                ToplamFatura = await _context.Faturalar.CountAsync(),
                ToplamGelenFatura = await _context.Faturalar
                    .Where(f => f.FaturaTipi == FaturaTipi.Gelen)
                    .CountAsync(),
                ToplamGidenFatura = await _context.Faturalar
                    .Where(f => f.FaturaTipi == FaturaTipi.Giden)
                    .CountAsync(),
                ToplamGelenTutar = await _context.Faturalar
                    .Where(f => f.FaturaTipi == FaturaTipi.Gelen)
                    .SumAsync(f => f.GenelToplam),
                ToplamGidenTutar = await _context.Faturalar
                    .Where(f => f.FaturaTipi == FaturaTipi.Giden)
                    .SumAsync(f => f.GenelToplam),
                SonFaturalar = await _context.Faturalar
                    .Include(f => f.Musteri)
                    .OrderByDescending(f => f.FaturaTarihi)
                    .Take(5)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
