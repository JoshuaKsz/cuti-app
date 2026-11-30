using CutiApp2.DTOs.Auth;

namespace CutiApp2.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<List<UserSummary>?> getAllAsync();
    }
}
