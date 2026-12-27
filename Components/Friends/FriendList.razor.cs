using Diffnet.Models;
using Microsoft.AspNetCore.Components;

namespace Diffnet.Components.Friends;

public partial class FriendList : ComponentBase
{
    [Parameter] public List<Friendship> Items { get; set; } = [];
    [Parameter] public RenderFragment<Friendship>? ActionsTemplate { get; set; }
    [Parameter] public ulong UserId { get; set; }
}