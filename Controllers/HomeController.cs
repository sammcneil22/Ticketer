using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Ticketer.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Ticketer.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TicketerContext _context;

        public HomeController(ILogger<HomeController> logger, TicketerContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            var latestConcerts = await _context.Events
                .OrderByDescending(c => c.Id)
                .Take(4)
                .ToListAsync();

            return View(latestConcerts);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
