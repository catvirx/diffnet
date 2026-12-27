using Diffnet.Models;
using Diffnet.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Diffnet.Components.Messenger;


public partial class MessageInput(ChatService chatService, CurrentUserService currentUserService, IJSRuntime jsRuntime) : ComponentBase
{
   private ElementReference _textArea;
   private IJSObjectReference? _jsModule;
   private IJSObjectReference? _handlerRef;
   private DotNetObjectReference<MessageInput>? _dotNetRef;
   
   protected override async Task OnAfterRenderAsync(bool firstRender)
   {
      if (!firstRender) return;

      _jsModule = await jsRuntime.InvokeAsync<IJSObjectReference>( "import", "./Components/Messenger/MessageInput.razor.js");
      _dotNetRef = DotNetObjectReference.Create(this);
      _handlerRef = await _jsModule.InvokeAsync<IJSObjectReference>( "enterHandler", _textArea, _dotNetRef);
   }

   [JSInvokable]
   public async Task Send(string text)
   {
      if (string.IsNullOrWhiteSpace(text)) return;

      User? currentUser = await currentUserService.GetCurrentUserAsync();

      if (currentUser is not null)
      { 
         await chatService.AddMessageAsync(text, currentUser);
      }
   }
   
   private async Task SendFromButton()
   {
      if (_jsModule is null) return;

      string text = await _jsModule.InvokeAsync<string>("consumeValue", _textArea);
      await Send(text);
   }
   
   public async ValueTask DisposeAsync()
   {
      try
      {
         if (_handlerRef is not null)
         {
            await _handlerRef.InvokeVoidAsync("dispose");
            await _handlerRef.DisposeAsync();
         }

         if (_jsModule is not null)
         {
            await _jsModule.DisposeAsync();
         }
      }
      catch (JSDisconnectedException) {}
      finally
      {
         _dotNetRef?.Dispose();
      }
   }
}