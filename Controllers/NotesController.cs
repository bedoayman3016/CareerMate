using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CareerMate.Data;
using CareerMate.Models;
using CareerMate.Models.DTOs;
using System;

namespace CareerMate.Controllers
{
    [ApiController]
    [Route("api/notes")]
    public class NotesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public NotesController(ApplicationDbContext db) => _db = db;

        // GET: api/notes?userId=&jobPostId=&applicationId=
        [HttpGet]
        public async Task<ActionResult<List<NoteDto>>> GetAll(
            [FromQuery] string? userId,
            [FromQuery] int? jobPostId,
            [FromQuery] int? applicationId)
        {
            var q = _db.Notes.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(userId)) q = q.Where(n => n.UserId == userId);
            if (jobPostId.HasValue) q = q.Where(n => n.JobPostId == jobPostId.Value);
            if (applicationId.HasValue) q = q.Where(n => n.ApplicationId == applicationId.Value);

            var list = await q
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NoteDto
                {
                    Id = n.Id,
                    UserId = n.UserId,
                    JobPostId = n.JobPostId,
                    ApplicationId = n.ApplicationId,
                    Content = n.Content,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST: api/notes
        [HttpPost]
        public async Task<ActionResult<NoteDto>> Create(NoteCreateDto input)
        {
            if (input.JobPostId is null && input.ApplicationId is null)
                return BadRequest("Either JobPostId or ApplicationId must be provided.");

            var entity = new Note
            {
                UserId = input.UserId,
                JobPostId = input.JobPostId,
                ApplicationId = input.ApplicationId,
                Content = input.Content,
                CreatedAt = DateTime.UtcNow
            };

            _db.Notes.Add(entity);
            await _db.SaveChangesAsync();

            var dto = new NoteDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                JobPostId = entity.JobPostId,
                ApplicationId = entity.ApplicationId,
                Content = entity.Content,
                CreatedAt = entity.CreatedAt
            };

            return CreatedAtAction(nameof(GetAll), new { userId = dto.UserId }, dto);
        }

        // DELETE: api/notes/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Notes.FindAsync(id);
            if (entity is null) return NotFound();

            _db.Notes.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
