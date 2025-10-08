using JobApplicationTracker.DTOs;

namespace JobApplicationTracker.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterUserAsync(UserRequestDto userDto);
        Task<UserResponseDto?> GetUserByIdAsync(int id);
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
        Task<UserResponseDto?> AuthenticateAsync(string email, string password);
    }
}
