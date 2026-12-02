namespace BlogPost.Application.Interfaces.Repositories
{
    public interface IAuthRepository
    {
        Task<(bool Succeeded, string? Email, List<string> Roles)> LoginAsync(string email, string password);
        Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(string email, string password);
    }
}
