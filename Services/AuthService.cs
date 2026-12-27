using System.Globalization;
using Diffnet.Data;
using Diffnet.Models;
using Microsoft.EntityFrameworkCore;

namespace Diffnet.Services;


public class AuthService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<User?> AddUserAsync(string name, string username, string password)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();
        
        if (string.IsNullOrWhiteSpace(name))
        {
            name = username;
        }

        int passwordVisualLength = new StringInfo(password).LengthInTextElements;
        int nameVisualLength = new StringInfo(name).LengthInTextElements;
        bool isValid = username.Length is >=3 and <=20 
                       && username.All(c => char.IsAsciiLetterOrDigit(c) || c == '_' || c == '.' || c == '-') 
                       && nameVisualLength is <= 32 
                       && passwordVisualLength is >= 3 and <= 100;
        
        if (isValid)
        {
            User user = new User
            {
                Username = username.Trim().ToLowerInvariant(),
                Password = password,
                Profile = new UserProfile
                {
                    Nickname = name
                }
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return user;
        }

        return null;
    }

    
    
    public async Task<User?> UserAuthenticationAsync(string username, string password)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();

        username = username.Trim().ToLowerInvariant();

        return await db.Users.FirstOrDefaultAsync(u => username == u.Username && password == u.Password);
    }
    
    
    
    public async Task<User?> GetUserByIdAsync(ulong userId)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();
        return await db.Users.FindAsync(userId);
    }
}