using Diffnet.Data;
using Diffnet.Models;
using Microsoft.EntityFrameworkCore;

namespace Diffnet.Services;

public class ProfileService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<UserProfile?> GetProfileByIdAsync(ulong userId)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();
        return await db.UserProfiles.FindAsync(userId);
    }

    public async Task<UserProfile?> GetProfileByUsernameAsync(string username)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();
        return await db.UserProfiles.AsNoTracking().FirstOrDefaultAsync(p => p.User.Username == username);
    }
}