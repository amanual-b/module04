using AddisEatsRestaurants.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AddisEatsRestaurants.Api.Services.HubNotificationServices;

public class OrderNotifier
{
    private readonly IHubContext<OrderHub> _hubContext;

    public OrderNotifier(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task StatusChangedAsync(int orderId, string status)
    {
        var groupName = $"order-{orderId}";

        var update = new
        {
            orderId = orderId,
            Status = status
        };

        await _hubContext.Clients.Group(groupName).SendAsync("OrderStatusChanged", update);
    }
}