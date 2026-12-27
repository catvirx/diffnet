using Diffnet.Data;
using Diffnet.Models;
using Microsoft.EntityFrameworkCore;

namespace Diffnet.Services;

public class ChatService(IDbContextFactory<AppDbContext> dbFactory)
{
    public event Action<Message>? OnMessageReceived;

    public async Task AddMessageAsync(string text, User sender)
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();

        Message msg = new Message
        {
            SenderId = sender.Id,
            Text = text,
            CreatedAt = DateTime.UtcNow    
        };

        db.Messages.Add(msg);
        await db.SaveChangesAsync();

        msg.Sender = sender;
        OnMessageReceived?.Invoke(msg);
    }

    public async Task<List<Message>> GetMessagesAsync()
    {
        await using AppDbContext db = await dbFactory.CreateDbContextAsync();
        return await db.Messages
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new Message
            {
                Id = m.Id,
                Text = m.Text,
                CreatedAt = m.CreatedAt,
                SenderId = m.SenderId,
                Sender = new User
                {
                    Id = m.SenderId,
                    Profile = new UserProfile
                    {
                        Nickname = m.Sender.Profile.Nickname
                    }
                }
            })      
            .ToListAsync();
    }
    
    
}