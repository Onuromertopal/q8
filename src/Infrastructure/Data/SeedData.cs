using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<DataContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            string userId1 = string.Empty;
            string userId2 = string.Empty;

            if (!userManager.Users.Any())
            {
                var user1 = new IdentityUser
                {
                    Id = "user_1",
                    UserName = "alic_veli@eposta.com",
                    Email = "ali_veli@eposta.com",
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(user1, "Sifre123!");
                userId1 = user1.Id;

                var user2 = new IdentityUser
                {
                    Id = "user_2",
                    UserName = "ayse_fatma@eposta.com",
                    Email = "ayse_fatma@eposta.com",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user2, "Sifre123!");
                userId2 = user2.Id;
            }
            else
            {

                userId1 = (await userManager.FindByNameAsync("ali_veli@eposta.com"))?.Id;
                userId2 = (await userManager.FindByNameAsync("ayse_fatma@eposta.com"))?.Id;
            }


            if (!context.Products.Any())
            {
                var products = new List<Product>
                {
                    new Product { Name = "Laptop X", Price = 25000.00m, Stock = 50 },
                    new Product { Name = "Mekanik Klavye", Price = 1200.50m, Stock = 200 },
                    new Product { Name = "Kablosuz Mouse", Price = 750.00m, Stock = 300 },
                    new Product { Name = "4K Monitör", Price = 8500.00m, Stock = 100 }
                };
                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync(); 
            }

            if (!context.Orders.Any() && !string.IsNullOrEmpty(userId1) && !string.IsNullOrEmpty(userId2))
            {

                var laptop = await context.Products.FirstOrDefaultAsync(p => p.Name == "Laptop X");
                var klavye = await context.Products.FirstOrDefaultAsync(p => p.Name == "Mekanik Klavye");
                var mouse = await context.Products.FirstOrDefaultAsync(p => p.Name == "Kablosuz Mouse");

                if (laptop != null && klavye != null && mouse != null)
                {
                    var orders = new List<Order>
                    {
                        new Order
                        {
                            UserId = userId1,
                            OrderDate = DateTime.Now.AddDays(-10),
                            OrderItems = new List<OrderItem>
                            {
                                new OrderItem { ProductId = laptop.Id, Quantity = 1 },
                                new OrderItem { ProductId = klavye.Id, Quantity = 1 }
                            }
                        },
                        new Order
                        {
                            UserId = userId2,
                            OrderDate = DateTime.Now.AddDays(-5),
                            OrderItems = new List<OrderItem>
                            {
                                new OrderItem { ProductId = mouse.Id, Quantity = 2 },
                                new OrderItem { ProductId = klavye.Id, Quantity = 1 }
                            }
                        }
                    };

                    await context.Orders.AddRangeAsync(orders);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}