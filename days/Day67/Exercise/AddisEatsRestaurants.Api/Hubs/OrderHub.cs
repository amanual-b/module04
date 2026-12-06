using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEatsRestaurants.Api.Hubs;

public class OrderHub : Hub
{
    public async Task Watch(int orderId)
    {
        var groupName = $"order-{orderId}";

        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }
}