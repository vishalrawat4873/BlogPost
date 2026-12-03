using BlogPost.Application.DTOs.Auth;
using BlogPost.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlogPost.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var response = await _authService.LoginAsync(loginRequestDto);
            if (response is not null)
            {
                return Ok(response);
            }

            ModelState.AddModelError("", "Email or Password Incorrect");
            return ValidationProblem(ModelState);
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var (succeeded, errors) = await _authService.RegisterAsync(registerRequestDto);
            if (succeeded)
            {
                return Ok();
            }

            foreach (var error in errors)
            {
                ModelState.AddModelError("", error);
            }

            return ValidationProblem(ModelState);
        }

        [HttpPost]
        [Route("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordRequestDto forgotPasswordRequestDto,
            CancellationToken cancellationToken)
        {
            await _authService.ForgotPasswordAsync(forgotPasswordRequestDto, cancellationToken);
            return Ok(new { message = "If the email exists, a reset link has been sent." });
        }

        [HttpPost]
        [Route("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto resetPasswordRequestDto)
        {
            var (succeeded, errors) = await _authService.ResetPasswordAsync(resetPasswordRequestDto);
            if (succeeded)
            {
                return Ok(new { message = "Password has been reset successfully." });
            }

            foreach (var error in errors)
            {
                ModelState.AddModelError("", error);
            }

            return ValidationProblem(ModelState);
        }
    }
}
