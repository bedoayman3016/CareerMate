using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CareerMate.Data;
using CareerMate.Models;
using CareerMate.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CareerMate.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public JobsController(ApplicationDbContext db) => _db = db;

        // ---------- LIST ----------
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var jobs = await _db.JobPosts
                .AsNoTracking()
                .Include(j => j.Company)
                .OrderByDescending(j => j.PostedAt)
                .ToListAsync();

            return View(jobs);
        }

        // ---------- CREATE ----------
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // اعرض بس الشركات اللي انت مالكها (اختياري بس منطقي)
            var companies = await _db.Companies
                .AsNoTracking()
                .Where(c => c.OwnerId == userId)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Companies = new SelectList(companies, "Id", "Name");
            return View(new JobPostCreateDto());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(JobPostCreateDto input)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // تأكد إن الشركة فعلاً بتاعة المستخدم (حماية بسيطة)
            var companyOwned = await _db.Companies
                .AnyAsync(c => c.Id == input.CompanyId && c.OwnerId == userId);

            if (!companyOwned)
                ModelState.AddModelError(nameof(input.CompanyId), "Invalid company selection.");

            if (!ModelState.IsValid)
            {
                // اعادة تعبئة القائمة
                var companies = await _db.Companies
                    .AsNoTracking()
                    .Where(c => c.OwnerId == userId)
                    .OrderBy(c => c.Name)
                    .ToListAsync();
                ViewBag.Companies = new SelectList(companies, "Id", "Name", input.CompanyId);
                return View(input);
            }

            var entity = new JobPost
            {
                Title = input.Title,
                Description = input.Description,
                Location = input.Location,
                EmploymentType = input.EmploymentType,
                WorkMode = input.WorkMode,
                CompanyId = input.CompanyId,
                PostedAt = System.DateTime.UtcNow
            };

            _db.JobPosts.Add(entity);
            await _db.SaveChangesAsync();

            TempData["JobsMessage"] = "Job created successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
