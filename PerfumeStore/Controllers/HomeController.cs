using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerfumeStore.Models;

namespace PerfumeStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly PerfumeDbContext _context;

        public HomeController(PerfumeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var latest = await _context.Perfumes
                .OrderByDescending(p => p.PerfumeID)
                .Take(8)
                .ToListAsync();
            return View(latest);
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
