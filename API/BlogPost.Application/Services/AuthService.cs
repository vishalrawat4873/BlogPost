using BlogPost.Application.DTOs.Auth;
using BlogPost.Application.Interfaces.Repositories;
using BlogPost.Application.Interfaces.Services;

namespace BlogPost.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;

        public AuthService(
            IAuthRepository authRepository,
            ITokenService tokenService,
            IEmailService emailService)
        {
            _authRepository = authRepository;
            _tokenService = tokenService;
            _emailService = emailService;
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

        public async Task ForgotPasswordAsync(
            ForgotPasswordRequestDto forgotPasswordRequestDto,
            CancellationToken cancellationToken = default)
        {
            var (email, token) = await _authRepository.GeneratePasswordResetTokenAsync(forgotPasswordRequestDto.Email);
            if (email is null || token is null)
            {
                return;
            }

            var resetLink = $"http://localhost:4200/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
            var htmlBody = $"<p>Click <a href=\"{resetLink}\">here</a> to reset your password.</p>";

            await _emailService.SendAsync(email, "Reset your password", htmlBody, cancellationToken);
        }

        public Task<(bool Succeeded, IEnumerable<string> Errors)> ResetPasswordAsync(
            ResetPasswordRequestDto resetPasswordRequestDto)
        {
            return _authRepository.ResetPasswordAsync(
                resetPasswordRequestDto.Email,
                resetPasswordRequestDto.Token,
                resetPasswordRequestDto.NewPassword);
        }
    }
}
