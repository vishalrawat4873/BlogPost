using BlogPost.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BlogPost.Infrastructure.Repositories
{ 
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AuthRepository(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<(bool Succeeded, string? Email, List<string> Roles)> LoginAsync(string email, string password)
        {
            var identityUser = await _userManager.FindByEmailAsync(email.Trim());
            if (identityUser is null)
            {
                return (false, null, new List<string>());
            }

            var isValidPassword = await _userManager.CheckPasswordAsync(identityUser, password);
            if (!isValidPassword)
            {
                return (false, null, new List<string>());
            }

            var roles = await _userManager.GetRolesAsync(identityUser);
            return (true, identityUser.Email ?? email.Trim(), roles.ToList());
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(string email, string password)
        {
            var trimmedEmail = email.Trim();
            var user = new IdentityUser
            {
                UserName = trimmedEmail,
                Email = trimmedEmail
            };

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                return (false, createResult.Errors.Select(e => e.Description));
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Reader");
            if (!roleResult.Succeeded)
            {
                return (false, roleResult.Errors.Select(e => e.Description));
            }

            return (true, Enumerable.Empty<string>());
        }

        public async Task<(string? Email, string? Token)> GeneratePasswordResetTokenAsync(string email)
        {
            var identityUser = await _userManager.FindByEmailAsync(email.Trim());
            if (identityUser is null || string.IsNullOrWhiteSpace(identityUser.Email))
            {
                return (null, null);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(identityUser);
            return (identityUser.Email, token);
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> ResetPasswordAsync(
            string email,
            string token,
            string newPassword)
        {
            var identityUser = await _userManager.FindByEmailAsync(email.Trim());
            if (identityUser is null)
            {
                return (false, new[] { "Invalid password reset request." });
            }

            var result = await _userManager.ResetPasswordAsync(identityUser, token, newPassword);
            if (!result.Succeeded)
            {
                return (false, result.Errors.Select(e => e.Description));
            }

            return (true, Enumerable.Empty<string>());
        }
    }
}
