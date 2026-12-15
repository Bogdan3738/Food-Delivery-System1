using PZ17.Models;

namespace PZ17.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Customers.Any()) return;

        var customers = new List<Customer>
        {
            new() { FullName = "Иван Иванов", Email = "ivanov@mail.ru", Phone = "+79001112233", Address = "ул. Ленина, 1" },
            new() { FullName = "Мария Петрова", Email = "petrova@mail.ru", Phone = "+79004445566", Address = "ул. Мира, 12" },
            new() { FullName = "Петр Сидоров", Email = "sidorov@mail.ru", Phone = "+79007778899", Address = "пр. Победы, 5" },
            new() { FullName = "Анна Орлова", Email = "orlova@mail.ru", Phone = "+79001020304", Address = "ул. Садовая, 8" },
            new() { FullName = "Сергей Кузнецов", Email = "kuznetsov@mail.ru", Phone = "+79005060708", Address = "ул. Гагарина, 3" }
        };

        var restaurants = new List<Restaurant>
        {
            new() { Name = "Пельменная №1", Address = "ул. Центральная, 10", Rating = 4.5 },
            new() { Name = "Суши Токио", Address = "ул. Морская, 2", Rating = 4.8 },
            new() { Name = "Пицца Мия", Address = "пр. Мира, 15", Rating = 4.2 },
            new() { Name = "Бургер Хаус", Address = "ул. Советская, 7", Rating = 4.0 },
            new() { Name = "Веган Кафе", Address = "ул. Зелёная, 20", Rating = 4.6 }
        };

        context.Customers.AddRange(customers);
        context.Restaurants.AddRange(restaurants);
        context.SaveChanges();

        var dishes = new List<Dish>
        {
            new() { Name = "Пельмени классические", Description = "С говядиной и свининой", Price = 350, RestaurantId = restaurants[0].Id },
            new() { Name = "Ролл Филадельфия", Description = "Лосось, сыр, огурец", Price = 590, RestaurantId = restaurants[1].Id },
            new() { Name = "Пицца Маргарита", Description = "Томаты, моцарелла, базилик", Price = 450, RestaurantId = restaurants[2].Id },
            new() { Name = "Бургер Чизбургер", Description = "Говядина, сыр, соус", Price = 320, RestaurantId = restaurants[3].Id },
            new() { Name = "Салат Веган", Description = "Овощи, тофу, оливковое масло", Price = 280, RestaurantId = restaurants[4].Id }
        };

        context.Dishes.AddRange(dishes);
        context.SaveChanges();

        var orders = new List<Order>
        {
            new() { CustomerId = customers[0].Id, RestaurantId = restaurants[0].Id, OrderDate = DateTime.Now.AddDays(-5), Status = "Delivered", TotalAmount = 350 },
            new() { CustomerId = customers[1].Id, RestaurantId = restaurants[1].Id, OrderDate = DateTime.Now.AddDays(-4), Status = "Delivered", TotalAmount = 590 },
            new() { CustomerId = customers[2].Id, RestaurantId = restaurants[2].Id, OrderDate = DateTime.Now.AddDays(-3), Status = "Cooking", TotalAmount = 450 },
            new() { CustomerId = customers[3].Id, RestaurantId = restaurants[3].Id, OrderDate = DateTime.Now.AddDays(-2), Status = "New", TotalAmount = 320 },
            new() { CustomerId = customers[4].Id, RestaurantId = restaurants[4].Id, OrderDate = DateTime.Now.AddDays(-1), Status = "Cancelled", TotalAmount = 280 }
        };

        context.Orders.AddRange(orders);
        context.SaveChanges();

        var orderItems = new List<OrderItem>
        {
            new() { OrderId = orders[0].Id, DishId = dishes[0].Id, Quantity = 1, UnitPrice = 350 },
            new() { OrderId = orders[1].Id, DishId = dishes[1].Id, Quantity = 1, UnitPrice = 590 },
            new() { OrderId = orders[2].Id, DishId = dishes[2].Id, Quantity = 1, UnitPrice = 450 },
            new() { OrderId = orders[3].Id, DishId = dishes[3].Id, Quantity = 1, UnitPrice = 320 },
            new() { OrderId = orders[4].Id, DishId = dishes[4].Id, Quantity = 1, UnitPrice = 280 }
        };

        context.OrderItems.AddRange(orderItems);
        context.SaveChanges();
    }
}