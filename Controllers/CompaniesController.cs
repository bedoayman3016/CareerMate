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
    public class CompaniesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CompaniesController(ApplicationDbContext db) => _db = db;

        // ========== LIST ==========
        [HttpGet("/companies")]
        public async Task<IActionResult> Index()
        {
            var list = await _db.Companies
                .AsNoTracking()
                .Include(c => c.Owner)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            // نحتاج الـ userId عشان نحدد الأزرار (Edit/Delete) للمالك فقط
            ViewBag.CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return View(list);
        }

        // ========== CREATE ==========
        [Authorize]
        [HttpGet("/companies/create")]
        public IActionResult Create() => View(new CompanyUpsertDto());

        [Authorize]
        [HttpPost("/companies/create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompanyUpsertDto input)
        {
            if (!ModelState.IsValid) return View(input);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var entity = new Company
            {
                Name = input.Name.Trim(),
                Website = input.Website?.Trim(),
                Industry = input.Industry?.Trim(),
                Location = input.Location?.Trim(),
                Description = input.Description,
                OwnerId = userId!,
                CreatedAt = System.DateTime.UtcNow
            };

            _db.Companies.Add(entity);
            await _db.SaveChangesAsync();

            TempData["CompaniesMessage"] = "Company created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ========== EDIT ==========
        [Authorize]
        [HttpGet("/companies/{id:int}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var company = await _db.Companies.FirstOrDefaultAsync(c => c.Id == id);
            if (company is null) return NotFound();

            if (company.OwnerId != userId) return Forbid();

            var vm = new CompanyUpsertDto
            {
                Name = company.Name,
                Website = company.Website,
                Industry = company.Industry,
                Location = company.Location,
                Description = company.Description
            };
            ViewBag.CompanyId = company.Id;

            return View(vm);
        }

        [Authorize]
        [HttpPost("/companies/{id:int}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CompanyUpsertDto input)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var company = await _db.Companies.FirstOrDefaultAsync(c => c.Id == id);
            if (company is null) return NotFound();
            if (company.OwnerId != userId) return Forbid();

            if (!ModelState.IsValid)
            {
                ViewBag.CompanyId = company.Id;
                return View(input);
            }

            company.Name = input.Name.Trim();
            company.Website = input.Website?.Trim();
            company.Industry = input.Industry?.Trim();
            company.Location = input.Location?.Trim();
            company.Description = input.Description;

            await _db.SaveChangesAsync();

            TempData["CompaniesMessage"] = "Company updated.";
            return RedirectToAction(nameof(Index));
        }

        // ========== DELETE ==========
        [Authorize]
        [HttpPost("/companies/{id:int}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var company = await _db.Companies.FirstOrDefaultAsync(c => c.Id == id);
            if (company is null)
            {
                TempData["CompaniesMessage"] = "Company not found.";
                return RedirectToAction(nameof(Index));
            }

            if (company.OwnerId != userId) return Forbid();

            _db.Companies.Remove(company);
            await _db.SaveChangesAsync();

            TempData["CompaniesMessage"] = "Company deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
