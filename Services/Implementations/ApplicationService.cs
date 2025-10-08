using JobApplicationTracker.Data;
using JobApplicationTracker.DTOs;
using JobApplicationTracker.Models;
using JobApplicationTracker.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Services.Implementations
{
    public class ApplicationService : IApplicationService
    {
        private readonly ApplicationDbContext _context;

        public ApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApplicationResponseDto> CreateApplicationAsync(ApplicationRequestDto appDto)
        {
            var application = new Application
            {
                UserId = appDto.UserId,
                RoleId = appDto.RoleId,
                StatusId = appDto.StatusId,
                ResumeVersion = appDto.ResumeVersion,
                AppliedDate = DateTime.UtcNow
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            return new ApplicationResponseDto
            {
                ApplicationId = application.ApplicationId,
                UserId = application.UserId,
                RoleId = application.RoleId,
                StatusId = application.StatusId,
                AppliedDate = application.AppliedDate,
                UserName = (await _context.Users.FindAsync(appDto.UserId))?.Name ?? "Unknown",
                RoleTitle = (await _context.Roles.FindAsync(appDto.RoleId))?.Title ?? "Unknown",
                StatusName = (await _context.Statuses.FindAsync(appDto.StatusId))?.Name ?? "Unknown"
            };
        }

        public async Task<ApplicationResponseDto?> GetApplicationByIdAsync(int id)
        {
            var app = await _context.Applications
                .Include(a => a.User)
                .Include(a => a.Role)
                .Include(a => a.Status)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (app == null) return null;

            return new ApplicationResponseDto
            {
                ApplicationId = app.ApplicationId,
                UserId = app.UserId,
                UserName = app.User.Name,
                RoleId = app.RoleId,
                RoleTitle = app.Role.Title,
                StatusId = app.StatusId,
                StatusName = app.Status.Name,
                AppliedDate = app.AppliedDate,
            };
        }

        public async Task<IEnumerable<ApplicationResponseDto>> GetApplicationsByUserIdAsync(int userId)
        {
            return await _context.Applications
                .Where(a => a.UserId == userId)
                .Include(a => a.Role)
                .Include(a => a.Status)
                .Select(a => new ApplicationResponseDto
                {
                    ApplicationId = a.ApplicationId,
                    UserId = a.UserId,
                    UserName = a.User.Name,
                    RoleId = a.RoleId,
                    RoleTitle = a.Role.Title,
                    StatusId = a.StatusId,
                    StatusName = a.Status.Name,
                    AppliedDate = a.AppliedDate,
                })
                .ToListAsync();
        }

        public async Task<bool> UpdateApplicationStatusAsync(int applicationId, int statusId)
        {
            var app = await _context.Applications.FindAsync(applicationId);
            if (app == null) return false;

            app.StatusId = statusId;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
