using System;
using System.Linq;
using Task11.Data;
using Task11.Models;

namespace Task11.Queries
{
    //public class LINQQueries
    //{
    internal class Program
    {
        static void Main(string[] args)
        {

            ApplicationDbContext _context = new ApplicationDbContext();

            // 1- List all customers' first and last names along with their email addresses
            var customers = _context.Customers.Select(c => new { c.FirstName, c.LastName, c.Email });

            foreach (var customer in customers)
            {
                Console.WriteLine($"{customer.FirstName} {customer.LastName} - {customer.Email}");
            }

            // 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3)
            var orders = _context.Orders.Where(o => o.StaffId == 3);

            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Date: {order.OrderDate}");
            }

            // 3- Get all products that belong to a category named "Mountain Bikes"
            var products = _context.Products.Where(p => p.Category.CategoryName == "Mountain Bikes");

            foreach (var p in products)
            {
                Console.WriteLine($"{p.ProductName} - {p.Category.CategoryName}");
            }

            // 4- Count the total number of orders per store
            var orderCounts = _context.Orders.GroupBy(o => o.StoreId).Select(g => new { StoreId = g.Key, OrderCount = g.Count() });

            foreach (var item in orderCounts)
            {
                Console.WriteLine($"Store {item.StoreId}: {item.OrderCount} orders");
            }

            // 5- List all orders that have not been shipped yet (shipped_date is null)
            var orderss = _context.Orders.Where(o => o.ShippedDate == null);

            foreach (var order in orderss)
            {
                Console.WriteLine($"Order {order.OrderId} - Status: {order.OrderStatus}");
            }

            // 6- Display each customer's full name and the number of orders they have placed
            var customerOrders = _context.Customers.Select(c => new
                {
                    FullName = c.FirstName + " " + c.LastName,
                    OrderCount = c.Orders.Count
                });

            foreach (var item in customerOrders)
            {
                Console.WriteLine($"{item.FullName}: {item.OrderCount} orders");
            }

            // 7- List all products that have never been ordered (not found in order_items)
            var neverOrdered = _context.Products.Where(p => !p.OrderItems.Any());

            foreach (var p in neverOrdered)
            {
                Console.WriteLine($"{p.ProductName}");
            }

            // 8- Display products that have a quantity of less than 5 in any store stock
            var lowStockProducts = _context.Products.Where(p => p.Stocks.Any(s => s.Quantity < 5)).Select(p => new
                {
                    ProductName = p.ProductName,
                    StoreQuantities = p.Stocks.Where(s => s.Quantity < 5)
                });

            foreach (var p in lowStockProducts)
            {
                Console.WriteLine($"{p.ProductName}");
            }

            // 9- Retrieve the first product from the products table
            var firstProduct = _context.Products.FirstOrDefault();
            if (firstProduct != null)
            {
                Console.WriteLine($"{firstProduct.ProductName} - {firstProduct.ListPrice}");
            }

            // 10- Retrieve all products from the products table with a certain model year
            var product = _context.Products
                .Where(p => p.ModelYear == 2016);

            foreach (var p in products)
            {
                Console.WriteLine($"{p.ProductName} ({p.ModelYear})");
            }

            // 11- Display each product with the number of times it was ordered
            var productOrders = _context.Products.Select(p => new
                {
                    ProductName = p.ProductName,
                    OrderCount = p.OrderItems.Count
                });

            foreach (var item in productOrders)
            {
                Console.WriteLine($"{item.ProductName}: {item.OrderCount} times");
            }

            // 12- Count the number of products in a specific category
            var count = _context.Products
                .Where(p => p.CategoryId == 3)
                .Count();

            Console.WriteLine($"Total products in category {3}: {count}");

            // 13- Calculate the average list price of products
            var avgPrice = _context.Products
                .Average(p => p.ListPrice);

            Console.WriteLine($"Average price: {avgPrice:C}");

            // 14- Retrieve a specific product from the products table by ID
            product = _context.Products.Where(p => p.ProductId == 3);

            if (product != null)
            {
                Console.WriteLine($"{product.ProductName} - {product.ListPrice}");
            }

            // 15- List all products that were ordered with a quantity greater than 3 in any order
            var productss = _context.Products.Where(p => p.OrderItems.Any(oi => oi.Quantity > 3));

            foreach (var p in products)
            {
                Console.WriteLine($"{p.ProductName}");
            }
            //}

            // 16- Display each staff member's name and how many orders they processed
            var staffOrders = _context.Staffs
                .Select(s => new
                {
                    FullName = s.FirstName + " " + s.LastName,
                    OrderCount = s.Orders.Count
                })
                .ToList();

            foreach (var item in staffOrders)
            {
                Console.WriteLine($"{item.FullName}: {item.OrderCount} orders");
            }

            // 17- List active staff members only (active = true) along with their phone numbers
            var activeStaff = _context.Staffs
                .Where(s => s.Active == 1)
                .Select(s => new
                {
                    Name = s.FirstName + " " + s.LastName,
                    s.Phone
                })
                .ToList();

            foreach (var staff in activeStaff)
            {
                Console.WriteLine($"{staff.Name} - {staff.Phone}");
            }

            // 18- List all products with their brand name and category name
            var productts = _context.Products
                .Select(p => new
                {
                    p.ProductName,
                    BrandName = p.Brand.BrandName,
                    CategoryName = p.Category.CategoryName
                })
                .ToList();

            foreach (var p in products)
            {
                Console.WriteLine($"{p.ProductName} - {p.BrandName} - {p.CategoryName}");
            }

            // 19- Retrieve orders that are completed
            var completedOrders = _context.Orders
                .Where(o => o.OrderStatus == 4)
                .ToList();

            foreach (var order in completedOrders)
            {
                Console.WriteLine($"Order {order.OrderId} - Completed");
            }

            // 20- List each product with the total quantity sold (sum of quantity from order_items)
            var productSales = _context.Products
                    .Select(p => new
                    {
                        ProductName = p.ProductName,
                        TotalQuantitySold = p.OrderItems.Sum(oi => oi.Quantity)
                    })
                    .ToList();

            foreach (var item in productSales)
            {
                Console.WriteLine($"{item.ProductName}: {item.TotalQuantitySold} units sold");
            }
        
        
        }
    }
}
