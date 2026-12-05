using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;

Console.WriteLine("Enter API URL : ");
var apiUrl = Console.ReadLine();

if (string.IsNullOrWhiteSpace(apiUrl))
{
    Console.WriteLine("API URL is required.");
    return;
}

Console.WriteLine("Enter Your JWT token: ");
var token = Console.ReadLine();

if (string.IsNullOrWhiteSpace(token))
{
    Console.WriteLine("JWT token is required.");
    return;
}

Console.WriteLine("Enter Order Id: ");
var orderIdText = Console.ReadLine();

if(!int.TryParse(orderIdText, out var orderId))
{
    Console.WriteLine("Invalid order id.");
    return;
}

var connection = new HubConnectionBuilder()
    .WithUrl($"{apiUrl.Trim('/')}/hub/orders", options =>
    {
        options.AccessTokenProvider = () =>
            Task.FromResult<string?>(token);
    })
    .WithAutomaticReconnect()
    .Build();

connection.On<JsonElement>(
    "OrderStatusChanged",
    update =>
    {
        var receivedOrderId = update.GetProperty("orderId").GetInt32();
        var status = update.GetProperty("status").GetString();

        Console.WriteLine();
        Console.WriteLine("=============================");
        Console.WriteLine("LIVE ORDER UPDATE RECIVED!");
        Console.WriteLine($"Order ID: {receivedOrderId}");
        Console.WriteLine($"New Status: {status}");
        Console.WriteLine("=============================");
    });

connection.Reconnected += async connectionId =>
{
    Console.WriteLine("Reconnected to SignalR.");

    await connection.InvokeAsync("Watch", orderId);

    Console.WriteLine($"Watching order {orderId} again.");

};

try
{
    Console.WriteLine("Connecting to Addis Eats...");

    await connection.StartAsync();

    Console.WriteLine("Connected Successfully!");

    await connection.InvokeAsync("Watch", orderId);

    Console.WriteLine($"Now watching order {orderId}.");
    Console.WriteLine("Waiting for order update...");
    Console.WriteLine("press enter to stop.");

    Console.ReadLine();

    await connection.StopAsync();
}
catch (Exception ex)
{
    Console.WriteLine($"Connection error: {ex.Message}");
}
finally
{
    await connection.DisposeAsync();
}