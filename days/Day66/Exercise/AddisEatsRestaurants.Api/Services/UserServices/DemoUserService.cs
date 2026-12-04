using AddisEatsRestaurants.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEatsRestaurants.Api.Services.UserServices;

public class DemoUserService
{
    private readonly List<User> _user = new();

    public DemoUserService(IPasswordHasher<User> haser) 
    {
        var customer = new User
        {
            Id = 1,
            FullName = "Almaz Bekele",
            Phone = "0911234567",
            Role = "Customer",
            IsVerified = true,
        };

        customer.PasswordHash = haser.HashPassword(customer, "Addis@123");
         
        _user.Add(customer);

        var customer2 = new User
        {
            Id = 2,
            FullName = "Amanual",
            Phone = "0912234567",
            Role = "Customer",
            IsVerified = true,
        };

        customer2.PasswordHash = haser.HashPassword(customer2, "Addis@123");

        _user.Add(customer2);
    }

    public User? FindByPhone(string phone)
    {
        return _user.FirstOrDefault(u=> u.Phone == phone);
    }
}