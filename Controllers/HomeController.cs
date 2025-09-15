using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CareerMate.Data;
using CareerMate.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerMate.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager
        )
        {
            _logger = logger;
            _db = db;
            _userManager = userManager;
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            var vm = new HomeDashboardViewModel();

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                vm.CurrentUserName = user?.FullName?.Split(' ')[0];
            }

            vm.CompaniesCount = await _db.Companies.CountAsync();
            vm.JobsCount = await _db.JobPosts.CountAsync();
            vm.ApplicationsCount = await _db.Applications.CountAsync();

            vm.LatestJobs = await _db.JobPosts
                .AsNoTracking()
                .OrderByDescending(j => j.PostedAt)
                .Take(5)
                .Select(j => new SimpleJobItem
                {
                    Id = j.Id,
                    Title = j.Title,
                    PostedAt = j.PostedAt,
                    CompanyName = j.Company.Name
                })
                .ToListAsync();

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
