//Single Responsibility Principle



namespace SOLID_Fundamentals
{
    using System;
    using System.Collections.Generic;
    using System.Linq;


    public class OrderManagementService
    {
        private readonly List<Order> orders = new List<Order>();
        private readonly OrderProcessor _orderProcessor;
        private readonly ReportGenerator _reportGenerator;
        private readonly ExcelExporter _excelExporter;

        public OrderManagementService()
        {
            _orderProcessor = new OrderProcessor();
            _reportGenerator = new ReportGenerator();
            _excelExporter = new ExcelExporter();
        }

        public void AddOrder(Order order)
        {
            orders.Add(order);
            Console.WriteLine($"Order {order.Id} added");
        }

        public void ProcessOrder(int orderId)
        {
            var order = orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null)
            {
              
                _orderProcessor.ProcessOrder(order);
            }
        }

        public void GenerateMonthlyReport()
        {
            _reportGenerator.GenerateMonthlyReport(orders);
        }

        public void ExportToExcel(string filePath)
        {
            _excelExporter.ExportToExcel(orders, filePath);
        }
    }

    // Класс для обработки заказа
    public class OrderProcessor
    {
        private readonly PaymentProcessor _paymentProcessor;
        private readonly InventoryManager _inventoryManager;
        private readonly EmailSender _emailSender;
        private readonly DatabaseLogger _databaseLogger;
        private readonly ReceiptGenerator _receiptGenerator;

        public OrderProcessor()
        {
            _paymentProcessor = new PaymentProcessor();
            _inventoryManager = new InventoryManager();
            _emailSender = new EmailSender();
            _databaseLogger = new DatabaseLogger();
            _receiptGenerator = new ReceiptGenerator();
        }

        public void ProcessOrder(Order order)
        {
            Console.WriteLine($"Processing order {order.Id}");

            if (order.TotalAmount <= 0)
                throw new Exception("Invalid order amount");

            _paymentProcessor.ProcessPayment(order.PaymentMethod, order.TotalAmount);
            _inventoryManager.UpdateInventory(order.Items);
            _emailSender.SendEmail(order.CustomerEmail, $"Order {order.Id} processed");
            _databaseLogger.LogToDatabase($"Order {order.Id} processed at {DateTime.Now}");
            _receiptGenerator.GenerateReceipt(order);
        }
    }

    public class PaymentProcessor
    {
        public void ProcessPayment(string paymentMethod, decimal amount)
        {
            Console.WriteLine($"Processing payment of {amount:C} via {paymentMethod}");
        }
    }

    public class InventoryManager
    {
        public void UpdateInventory(List<string> items)
        {
            Console.WriteLine("Updating inventory...");
        }
    }

    public class EmailSender
    {
        public void SendEmail(string to, string message)
        {
            Console.WriteLine($"Sending email to {to}: {message}");
        }
    }

    public class DatabaseLogger
    {
        public void LogToDatabase(string message)
        {
            Console.WriteLine($"Logging to database: {message}");
        }
    }

    public class ReceiptGenerator
    {
        public void GenerateReceipt(Order order)
        {
            Console.WriteLine($"Generating receipt for order {order.Id}");
        }
    }

    public class ReportGenerator
    {
        public void GenerateMonthlyReport(List<Order> orders)
        {
            decimal totalRevenue = orders.Sum(o => o.TotalAmount);
            int totalOrders = orders.Count;
            Console.WriteLine($"Monthly Report: {totalOrders} orders, Revenue: {totalRevenue:C}");
        }
    }

    public class ExcelExporter
    {
        public void ExportToExcel(List<Order> orders, string filePath)
        {
            Console.WriteLine($"Exporting {orders.Count} orders to {filePath}");
        }
    }
}