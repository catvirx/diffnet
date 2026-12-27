using Diffnet.Models;
using Diffnet.Models.Forms;
using Diffnet.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Diffnet.Components.Pages;

public partial class Auth(IJSRuntime js, AuthService authService, NavigationManager nav) : ComponentBase
{
    private readonly LoginModel _loginModel = new();
    private readonly RegisterModel _registerModel = new();

    private bool _isRegister;
    
    private async Task SetCookie(ulong userId)
    {
        try
        {
            await js.InvokeVoidAsync("fetch", $"/api/set-cookie?userId={userId}", new { method = "POST" });
        }
        catch (JSDisconnectedException) {}
    }

    private async Task RegisterAsync()
    {
        User? createdUser = await authService.AddUserAsync(_registerModel.Nickname, _registerModel.Username, _registerModel.Password);

        if (createdUser is not null)
        {
            await SetCookie(createdUser.Id);
            nav.NavigateTo("/", forceLoad: true);
        }
    }

    private async Task LoginAsync()
    {
        User? user = await authService.UserAuthenticationAsync(_loginModel.Username, _loginModel.Password);

        if (user is not null)
        {
            await SetCookie(user.Id);
            nav.NavigateTo("/", forceLoad: true);
        }
    }
}