using Microsoft.AspNetCore.Mvc;
using JobApplicationTracker.DTOs;
using JobApplicationTracker.Services.Interfaces;

namespace JobApplicationTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly IApplicationService _applicationService;

        public ApplicationsController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ApplicationRequestDto appDto)
        {
            var result = await _applicationService.CreateApplicationAsync(appDto);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var app = await _applicationService.GetApplicationByIdAsync(id);
            if (app == null) return NotFound();
            return Ok(app);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var apps = await _applicationService.GetApplicationsByUserIdAsync(userId);
            return Ok(apps);
        }

        [HttpPut("{id}/status/{statusId}")]
        public async Task<IActionResult> UpdateStatus(int id, int statusId)
        {
            var success = await _applicationService.UpdateApplicationStatusAsync(id, statusId);
            if (!success) return NotFound();
            return Ok("Status updated successfully");
        }
    }
}
