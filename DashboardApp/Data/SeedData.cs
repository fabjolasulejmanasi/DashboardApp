using DashboardApp.Models;
using Microsoft.AspNetCore.Identity;

namespace DashboardApp.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            
            if (!context.Users.Any())
            {
                for (int i = 1; i <= 31; i++)
                {
                    var user = new IdentityUser
                    {
                        UserName = $"user{i}@test.com",
                        Email = $"user{i}@test.com",
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(user, "Test@1234");
                }
            }

            if (context.Products.Any()) return;

            var products = new List<Product>
            {
                new Product { Name = "Laptop",   Stock = 10, Price = 999.99m },
                new Product { Name = "Monitor",  Stock = 25, Price = 299.99m },
                new Product { Name = "Mouse",    Stock = 50, Price = 29.99m  },
                new Product { Name = "Keyboard", Stock = 40, Price = 49.99m  },
                new Product { Name = "Headset",  Stock = 15, Price = 79.99m  },
            };
            context.Products.AddRange(products);
            context.SaveChanges();

            var orders = new List<Order>();
            var rng = new Random(42);
            var productIds = context.Products.Select(p => p.Id).ToList();

            for (int month = 1; month <= 12; month++)
            {
                int count = rng.Next(3, 8);
                for (int i = 0; i < count; i++)
                {
                    orders.Add(new Order
                    {
                        OrderDate = new DateTime(2025, month, rng.Next(1, 28)),
                        TotalAmount = 0,
                        UserId = "seed-user"
                    });
                }
            }

            for (int month = 1; month <= 4; month++)
            {
                int count = rng.Next(4, 10);
                for (int i = 0; i < count; i++)
                {
                    orders.Add(new Order
                    {
                        OrderDate = new DateTime(2026, month, rng.Next(1, 22)),
                        TotalAmount = 0,
                        UserId = "seed-user"
                    });
                }
            }

            context.Orders.AddRange(orders);
            context.SaveChanges();

            var details = new List<OrderDetail>();
            foreach (var order in orders)
            {
                int numDetails = rng.Next(1, 4);
                decimal total = 0;
                for (int d = 0; d < numDetails; d++)
                {
                    var pid = productIds[rng.Next(productIds.Count)];
                    var price = context.Products.First(p => p.Id == pid).Price;
                    int qty = rng.Next(1, 5);
                    details.Add(new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductId = pid,
                        Quantity = qty,
                        UnitPrice = price
                    });
                    total += price * qty;
                }
                order.TotalAmount = total;
            }

            context.OrderDetails.AddRange(details);
            context.SaveChanges();
        }
    }
}