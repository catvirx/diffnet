using System.Security.Claims;
using Diffnet.Models;
using Diffnet.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Diffnet.Components.Pages;

public partial class Profile(AuthenticationStateProvider authStateProvider, NavigationManager nav,
    ProfileService profileService, UserRelationshipService relationshipService) : ComponentBase
{
    [Parameter] public string? Username { get; set; }

    private UserProfile? _profile;
    private ulong? _currentUserId;
    private bool _isOwnProfile;

    protected override async Task OnParametersSetAsync()
    {
        var authState = await authStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        if (user.Identity?.IsAuthenticated == true)
        {
            var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (ulong.TryParse(idClaim, out ulong id))
            {
                _currentUserId = id;
            }
        }
        
        

        if (string.IsNullOrWhiteSpace(Username))
        {
            
            if (_currentUserId is null)
            {
                nav.NavigateTo("/auth");
                return;
            }
            
            _profile = await profileService.GetProfileByIdAsync(_currentUserId.Value);

            if (_profile is not null)
            {
                _isOwnProfile = true;
            }
            else
            {
                nav.NavigateTo("/auth");
            }
        }
        else
        {
            Username = Username.Trim().ToLowerInvariant();
            _profile = await profileService.GetProfileByUsernameAsync(Username);
            if (_profile is null)
            {
                return;
            }
        }
    }

    private async Task FriendRequest()
    {
        if (_currentUserId is not null)
        {
            await relationshipService.SendFriendRequestAsync(_currentUserId.Value, _profile.UserId);
        }
    }
}