using BlogPost.Application.DTOs.Auth;

namespace BlogPost.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginRequestDto);
        Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterRequestDto registerRequestDto);
    }
}
