namespace SOLID_Fundamentals
{
    using System;
    using System.Collections.Generic;

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("       Заявка");
            Console.WriteLine("=======================");

            var orderService = new OrderManagementService();

            var order = new Order
            {
                Id = 1,
                TotalAmount = 100.50m,
                PaymentMethod = "Credit Card",
                CustomerEmail = "customer@example.com",
                CustomerPhone = "+1234567890",
                Items = new List<string> { "Item1", "Item2" }
            };

            orderService.AddOrder(order);
            orderService.ProcessOrder(1);

            orderService.GenerateMonthlyReport();
            orderService.ExportToExcel("orders.xlsx");

            Console.WriteLine("\n");
            Console.ReadKey();
        }
    }
}