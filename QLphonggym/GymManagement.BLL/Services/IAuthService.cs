using GymManagement.Common.DTOs;

namespace GymManagement.BLL.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    Task SeedDefaultUsersAsync();
}

