using System.Security.Claims;
using Diffnet.Models;
using Microsoft.AspNetCore.Components.Authorization;

namespace Diffnet.Services;

public class CurrentUserService : IDisposable
{
    private readonly AuthenticationStateProvider _authStateProvider;
    private readonly AuthService _authService;
    private User? _cachedUser;

    public CurrentUserService(AuthenticationStateProvider authStateProvider, AuthService authService)
    {
        _authStateProvider = authStateProvider;
        _authService = authService;
        
        _authStateProvider.AuthenticationStateChanged += OnAuthenticationStateChanged;
    }

    private void OnAuthenticationStateChanged(Task<AuthenticationState> task)
    {
        _cachedUser = null;
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        if (_cachedUser is not null)
            return _cachedUser;

        var authState = await _authStateProvider.GetAuthenticationStateAsync();
        var userIdStr = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!ulong.TryParse(userIdStr, out ulong userId))
            return null;

        _cachedUser = await _authService.GetUserByIdAsync(userId);
        return _cachedUser;
    }
    
    public void Dispose()
    {
        _authStateProvider.AuthenticationStateChanged -= OnAuthenticationStateChanged;
    }
}