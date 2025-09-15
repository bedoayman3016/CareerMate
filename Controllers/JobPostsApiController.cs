using System.Linq;
using System.Threading.Tasks;
using CareerMate.Data;
using CareerMate.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareerMate.Controllers
{
    [ApiController]
    [Route("api/job-posts")]
    public class JobPostsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public JobPostsApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var items = await _db.JobPosts
                .AsNoTracking()
                .OrderByDescending(j => j.PostedAt)
                .Select(j => new JobPostMiniDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    CompanyId = j.CompanyId,
                    CompanyName = j.Company.Name
                })
                .ToListAsync();

            return Ok(items);
        }
    }
}
