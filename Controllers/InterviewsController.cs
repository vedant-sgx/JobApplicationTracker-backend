using Microsoft.AspNetCore.Mvc;
using JobApplicationTracker.Data;
using JobApplicationTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InterviewsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InterviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(Interview interview)
        {
            _context.Interviews.Add(interview);
            await _context.SaveChangesAsync();
            return Ok(interview);
        }

        [HttpGet("application/{applicationId}")]
        public async Task<IActionResult> GetByApplication(int applicationId)
        {
            var interviews = await _context.Interviews
                .Where(i => i.ApplicationId == applicationId)
                .ToListAsync();
            return Ok(interviews);
        }
    }
}
