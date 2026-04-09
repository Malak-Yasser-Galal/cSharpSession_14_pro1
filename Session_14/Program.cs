using Castle.Core.Resource;
using Microsoft.EntityFrameworkCore;
using Session_14.Data;
using Session_14.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Session_14
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var options = new DbContextOptionsBuilder<ECommerceDbContext>()
        .UseSqlServer("Server=DESKTOP-H6MEIS4\\SQLEXPRESS;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;")
        .Options;

            // 2️⃣ إنشاء DbContext
            using var dbContext = new ECommerceDbContext(options);

            dbContext.Database.EnsureDeleted();  // تحذف الداتابيز كلها
            // 3️⃣ إنشاء الداتابيز لو مش موجودة
            dbContext.Database.EnsureCreated();

            // ======= Categories =======
            var electronics = new Category { Name = "Electronics" };
            var books = new Category { Name = "Books" };
            var clothes = new Category { Name = "Clothes" };

            // ======= Products =======
            var laptop = new Product { Name = "Laptop", Price = 1500, Category = electronics };
            var novel = new Product { Name = "Novel", Price = 30, Category = books };
            var tshirt = new Product { Name = "T-Shirt", Price = 25, Category = clothes };

            // ======= Customers =======
            var ali = new Customer { Name = "Ali", Email = "ali@example.com" };
            var malak = new Customer { Name = "Malak", Email = "malak99@gmail.com" };
            var yasser = new Customer { Name = "Yasser", Email = "yasser9@gmail.com" };

            // ======= Orders =======
            var order1 = new Order { Customer = ali, OrderDate = DateTime.Now };
            var order2 = new Order { Customer = malak, OrderDate = DateTime.Now.AddDays(-2) };
            var order3 = new Order { Customer = yasser, OrderDate = DateTime.Now.AddDays(-5) };
            var order4 = new Order { Customer = ali, OrderDate = DateTime.Now.AddDays(-1) }; // علي عنده أوردر ثاني

            // ======= OrderDetails =======
            var od1 = new OrderDetails { Order = order1, Product = laptop, Quantity = 1 };
            var od2 = new OrderDetails { Order = order2, Product = novel, Quantity = 2 };
            var od3 = new OrderDetails { Order = order3, Product = tshirt, Quantity = 3 };
            var od4 = new OrderDetails { Order = order4, Product = tshirt, Quantity = 2 };
            var od5 = new OrderDetails { Order = order4, Product = novel, Quantity = 1 }; // أوردر ثاني فيه منتجين

            // ======= إضافة للـ DbContext =======
            dbContext.Categories.AddRange(electronics, books, clothes);
            dbContext.Products.AddRange(laptop, novel, tshirt);
            dbContext.Customers.AddRange(ali, malak, yasser);
            dbContext.Orders.AddRange(order1, order2, order3, order4);
            dbContext.OrderDetails.AddRange(od1, od2, od3, od4, od5);

            // حفظ البيانات
            dbContext.SaveChanges();



            // ======= عرض العملاء والأوردرز =======
            var users = dbContext.Customers
                .Include(u => u.Orders)
                    .ThenInclude(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .ToList();

            foreach (var user in users)
            {
                Console.WriteLine($"Customer: {user.Name} ({user.Email})");

                foreach (var order in user.Orders)
                {
                    Console.WriteLine($"  Order Id: {order.Id} - Date: {order.OrderDate}");

                    foreach (var od in order.OrderDetails)
                    {
                        Console.WriteLine($"    Product: {od.Product.Name} - Price: {od.Product.Price} - Qty: {od.Quantity}");
                    }
                }
                Console.WriteLine("-------------------");
            }
        }
    }
}
