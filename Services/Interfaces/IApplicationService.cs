using JobApplicationTracker.DTOs;

namespace JobApplicationTracker.Services.Interfaces
{
    public interface IApplicationService
    {
        Task<ApplicationResponseDto> CreateApplicationAsync(ApplicationRequestDto appDto);
        Task<ApplicationResponseDto?> GetApplicationByIdAsync(int id);
        Task<IEnumerable<ApplicationResponseDto>> GetApplicationsByUserIdAsync(int userId);
        Task<bool> UpdateApplicationStatusAsync(int applicationId, int statusId);
    }
}
