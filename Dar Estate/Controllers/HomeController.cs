using System.Diagnostics;
using Dar_Estate.Data;
using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dar_Estate.Controllers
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
            ViewBag.FeaturedProperties = await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Agent)
                .Where(p => p.Status == PropertyStatus.Approved)
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToListAsync();

            ViewBag.TotalProperties = await _context.Properties
                .CountAsync(p => p.Status == PropertyStatus.Approved);
            ViewBag.TotalLocations = await _context.Properties
                .Where(p => p.Status == PropertyStatus.Approved)
                .Select(p => p.Location).Distinct().CountAsync();

            return View();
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
