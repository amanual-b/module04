using AddisEatsRestaurants.Api.Models;
using AddisEatsRestaurants.Api.DTOs;
using AddisEatsRestaurants.Api.Common;
using AddisEatsRestaurants.Api.Services.RestaurantServices;
using AddisEatsRestaurants.Api.Services.HubNotificationServices;

namespace AddisEatsRestaurants.Api.Services.OrderService;

public class OrderService : IOrderService
{
    //private static List<Order> _orders = new List<Order>();
    private static List<Order> _orders = new List<Order>()
    {
        new Order
        {
            Id = 1,
            RestaurantId = 1,
            MenuItemId = 1,
            CustomerId = 1,
            DeliveryAddress = "Addis Abeba, Ethiopia",
            CustomerName = "Almaz",
            CustomerPhone = "0911234567",
            Quantity = 2,
            TotalAmount = 500.00m,
            Status = "Pending"
        },
        new Order
        {
            Id = 2,
            RestaurantId = 2,
            MenuItemId = 3,
            CustomerId = 2,
            DeliveryAddress = "Addis Abeba, Ethiopia",
            CustomerName = "Amanual",
            CustomerPhone = "0912234567",
            Quantity = 1,
            TotalAmount = 100.00m,
            Status = "Pending"
        },
        new Order
        {
            Id = 3,
            RestaurantId = 1,
            MenuItemId = 1,
            CustomerId = 3,
            DeliveryAddress = "Addis Abeba, Ethiopia",
            CustomerName = "Nati",
            CustomerPhone = "0913234567",
            Quantity = 1,
            TotalAmount = 100.00m,
            Status = "Pending"
        }
    };

    private static int _nextId = 1;

    private readonly IRestaurantService _restaurantService;
    private readonly ILogger<OrderService> _logger;
    private readonly OrderNotifier _notifier;

    public OrderService(IRestaurantService restaurantService, ILogger<OrderService> logger, OrderNotifier notifier )
    {
        _restaurantService = restaurantService;
        _logger = logger;
        _notifier = notifier;
    }

    public Order? GetById(int id)
    {
        return _orders.FirstOrDefault(o => o.Id == id); 
    }

    public Result<Order> CreateOrder(CreateOrderDTO createDTO)
    {
        _logger.LogInformation(
            "placing Order for restaurant {Restaurant} in {DeliveyAddress}",
            createDTO.RestaurantID,
            createDTO.DeliveryAddress
        );

        var restaurant = _restaurantService.GetById(createDTO.RestaurantID);

        if (restaurant == null)
        {
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", "The selected restaurant not found", 404);
        }

        if(!restaurant.IsActive)
        {
            return Result<Order>.Fail("RESTAURANT_NOT_ACTIVE", "The selected restaurant is not active", 409);
        }

        Order o = new Order
        {
            Id = _nextId++,
            RestaurantId = createDTO.RestaurantID,
            MenuItemId = createDTO.MenuItemId,
            CustomerName = createDTO.CustomerName,
            CustomerPhone = createDTO.CustomerPhone,
            Quantity = createDTO.Quantity,
            TotalAmount = createDTO.TotalAmount
        };

        _orders.Add(o);

        _logger.LogInformation(
            "Order placed  for restaurant {Restaurant} in {DeliveyAddress}",
            createDTO.RestaurantID,
            createDTO.DeliveryAddress
        );

        return Result<Order>.Ok(o);

        
    }
    public async Task<Result<Order>> UpdateOrderStatus(int orderId, string newStatus)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);

        if(order is null)
        {
            return Result<Order>.Fail("ORDER_NOT_FOUND", "The specified order does not exist", 404);
        }

        order.Status = newStatus;

        _notifier.StatusChangedAsync(orderId, newStatus);

        return Result<Order>.Ok(order);
    }
    
}