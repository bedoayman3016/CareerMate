using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CareerMate.Data;
using CareerMate.Models;
using CareerMate.Models.DTOs;

namespace CareerMate.Controllers
{
    [ApiController]
    [Route("api/interviews")]
    public class InterviewsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public InterviewsController(ApplicationDbContext db) => _db = db;

        // GET: api/interviews?applicationId=5
        [HttpGet]
        public async Task<ActionResult<List<InterviewDto>>> GetAll([FromQuery] int? applicationId)
        {
            var q = _db.Interviews.AsNoTracking().AsQueryable();
            if (applicationId.HasValue) q = q.Where(i => i.ApplicationId == applicationId.Value);

            var list = await q.OrderBy(i => i.ScheduledAt)
                .Select(i => new InterviewDto
                {
                    Id = i.Id,
                    ApplicationId = i.ApplicationId,
                    ScheduledAt = i.ScheduledAt,
                    LocationOrLink = i.LocationOrLink,
                    Notes = i.Notes
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST: api/interviews
        [HttpPost]
        public async Task<ActionResult<InterviewDto>> Create(InterviewCreateDto input)
        {
            if (!await _db.Applications.AnyAsync(a => a.Id == input.ApplicationId))
                return BadRequest("Invalid ApplicationId.");

            var entity = new Interview
            {
                ApplicationId = input.ApplicationId,
                ScheduledAt = input.ScheduledAt,
                LocationOrLink = input.LocationOrLink,
                Notes = input.Notes
            };

            _db.Interviews.Add(entity);
            await _db.SaveChangesAsync();

            var dto = new InterviewDto
            {
                Id = entity.Id,
                ApplicationId = entity.ApplicationId,
                ScheduledAt = entity.ScheduledAt,
                LocationOrLink = entity.LocationOrLink,
                Notes = entity.Notes
            };

            return CreatedAtAction(nameof(GetAll), new { applicationId = dto.ApplicationId }, dto);
        }

        // DELETE: api/interviews/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Interviews.FindAsync(id);
            if (entity is null) return NotFound();

            _db.Interviews.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
