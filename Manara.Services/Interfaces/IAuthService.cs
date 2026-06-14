using Manara.Domain.Entities;

namespace Manara.Services.Interfaces;

public interface IAuthService
{
    Task<User?> LoginAsync(string username, string password);
    void Logout();
    User? CurrentUser { get; }
    bool IsLoggedIn { get; }
}
