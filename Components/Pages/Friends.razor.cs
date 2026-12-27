using Diffnet.Models;
using Diffnet.Services;
using Microsoft.AspNetCore.Components;

namespace Diffnet.Components.Pages;

public partial class Friends(UserRelationshipService friendshipService, CurrentUserService currentUserService)
    : ComponentBase
{
    public enum FriendTab
    {
        Friends,
        Requests,
        Sent,
        Follows
    }

    private FriendTab _activeTab;

    private User? _currentUser;
    private List<Friendship>? _friendships;

    private List<Friendship>? _friends;
    private List<Friendship>? _requests;
    private List<Friendship>? _sent;


    protected override async Task OnInitializedAsync()
    {
        _currentUser = await currentUserService.GetCurrentUserAsync();
        if (_currentUser is not null)
        {
            _friendships = await friendshipService.GetUserFriendshipsAsync(_currentUser.Id);

            _friends = _friendships.Where(f => f.Status == "Accepted").ToList();
            _requests = _friendships.Where(f => f.Status == "Pending" && f.ReceiverId == _currentUser.Id).ToList();
            _sent = _friendships.Where(f => f.Status == "Pending" && f.SenderId == _currentUser.Id).ToList();
        }
    }

    public async Task AcceptFriend(ulong friendshipId)
    {
        await friendshipService.AcceptFriendRequestAsync(friendshipId);
        var friendship = _requests.FirstOrDefault(f => f.Id == friendshipId);
        if (friendship is not null)
        {
            friendship.Status = "Accepted";
            _requests.Remove(friendship);
            _friends.Add(friendship);
        }
    }

    public async Task DeleteFriend(ulong friendshipId, List<Friendship> list)
    {
        await friendshipService.DeleteFriendshipAsync(friendshipId);
        var friendship = list.FirstOrDefault(f => f.Id == friendshipId);
        if (friendship is not null)
        {
            list.Remove(friendship);
        }
    }
}