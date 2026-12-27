using Diffnet.Models;
using Diffnet.Services;
using Microsoft.AspNetCore.Components;

namespace Diffnet.Components.Messenger;

public partial class MessageList(ChatService chatService) : ComponentBase, IDisposable
{
    private List<Message> _messages = new();

    protected override async Task OnInitializedAsync()
    {
        _messages = await chatService.GetMessagesAsync();
        chatService.OnMessageReceived += HandleMessageReceived;
    }
    
    private async void HandleMessageReceived(Message newMessage)
    {
        try
        {
            await InvokeAsync(() =>
            {
                _messages.Insert(0, newMessage);
                StateHasChanged();
            });
        }
        catch (ObjectDisposedException) {}
    }
    
    public void Dispose()
    {
        chatService.OnMessageReceived -= HandleMessageReceived;
    }
}