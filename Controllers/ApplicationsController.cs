using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CareerMate.Data;
using CareerMate.Models;
using CareerMate.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerMate.Controllers
{
    [Authorize]
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ApplicationsController(ApplicationDbContext db) => _db = db;

        // ---------- Web UI ----------
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var apps = await _db.Applications
                .Include(a => a.JobPost)
                .ThenInclude(j => j.Company)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            return View(apps);
        }

        // ---------- API ----------
        [HttpGet("api/applications")]
        public async Task<ActionResult> GetMyApplications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var list = await _db.Applications
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppliedAt)
                .Select(a => new ApplicationDto
                {
                    Id = a.Id,
                    JobPostId = a.JobPostId,
                    JobTitle = a.JobPost.Title,
                    CompanyName = a.JobPost.Company.Name,
                    Status = a.Status,
                    AppliedAt = a.AppliedAt,
                    CvUrl = a.CvUrl
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost("api/applications")]
        public async Task<ActionResult> Create(ApplicationCreateDto input)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // تأكد مفيش duplicated application لنفس الوظيفة
            var exists = await _db.Applications
                .AnyAsync(a => a.UserId == userId && a.JobPostId == input.JobPostId);

            if (exists) return Conflict("You already applied to this job.");

            var entity = new Application
            {
                UserId = userId!,
                JobPostId = input.JobPostId,
                Status = ApplicationStatus.Applied,
                AppliedAt = System.DateTime.UtcNow,
                LastStatusChangedAt = System.DateTime.UtcNow,
                CvUrl = input.CvUrl
            };

            _db.Applications.Add(entity);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMyApplications), new { }, null);
        }



        // داخل ApplicationsController (نفس الكنترولر الحالي)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var entity = await _db.Applications.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
            if (entity is null)
            {
                TempData["AppsMessage"] = "Application not found or not yours.";
                return RedirectToAction(nameof(Index));
            }
            _db.Applications.Remove(entity);
            await _db.SaveChangesAsync();
            TempData["AppsMessage"] = "Application deleted.";
            return RedirectToAction(nameof(Index));
        }


    }
}
