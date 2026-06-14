using Manara.Data;
using Manara.Domain.Entities;
using Manara.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Manara.Services.Implementations;

public class AuthService(ManaraDbContext context) : IAuthService
{
    public User? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser != null;

    public async Task<User?> LoginAsync(string username, string password)
    {
        var user = await context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        CurrentUser = user;
        return user;
    }

    public void Logout() => CurrentUser = null;
}
