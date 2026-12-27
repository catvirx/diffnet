using Diffnet.Data;
using Diffnet.Models;
using Microsoft.EntityFrameworkCore;

namespace Diffnet.Services;

public class UserRelationshipService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<string> SendFriendRequestAsync(ulong senderId, ulong receiverId)
    {
        if (senderId == receiverId) { return "you are receiver"; }
        
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();
        
        bool exists = await db.Friendships
            .AnyAsync(f => f.SenderId == senderId && f.ReceiverId == receiverId 
                           || f.SenderId == receiverId && f.ReceiverId == senderId);
        if (exists) { return "request exists"; }
        
        Friendship friendship = new Friendship
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Status = "Pending"
        };
            
        db.Friendships.Add(friendship);
        await db.SaveChangesAsync();
        return "ok";
    }

    public async Task<string> AcceptFriendRequestAsync(ulong id)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();

        Friendship? friendship = await db.Friendships.FindAsync(id);

        if (friendship is not null)
        {
            if (friendship.Status is "Pending")
            {
                friendship.Status = "Accepted";
                friendship.CreatedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
            }

            return "friendship status error";
        }
        return "friendship is null";
    }

    public async Task DeleteFriendshipAsync(ulong id)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();

        Friendship? friendship = await db.Friendships.FindAsync(id);

        if (friendship is not null)
        {
            db.Friendships.Remove(friendship);
            await db.SaveChangesAsync();
        }
    }

    public async Task<List<Friendship>> GetUserFriendshipsAsync(ulong userid)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();

        return await db.Friendships
            .AsNoTracking()
            .Include(f => f.Sender)
            .Include(f => f.Receiver)
            .Where(f => f.SenderId == userid || f.ReceiverId == userid)
            .ToListAsync();
    }
}