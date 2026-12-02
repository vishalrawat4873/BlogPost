using BlogPost.Application.DTOs.Auth;
using BlogPost.Application.Interfaces.Repositories;
using BlogPost.Application.Interfaces.Services;

namespace BlogPost.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly ITokenService _tokenService;

        public AuthService(IAuthRepository authRepository, ITokenService tokenService)
        {
            _authRepository = authRepository;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginRequestDto)
        {
            var (succeeded, email, roles) = await _authRepository.LoginAsync(
                loginRequestDto.Email,
                loginRequestDto.Password);

            if (!succeeded || email is null)
            {
                return null;
            }

            var token = _tokenService.CreateJwtToken(email, roles);

            return new LoginResponseDto
            {
                Email = email,
                Roles = roles,
                Token = token
            };
        }

        public Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterRequestDto registerRequestDto)
        {
            return _authRepository.RegisterAsync(registerRequestDto.Email, registerRequestDto.Password);
        }
    }
}
