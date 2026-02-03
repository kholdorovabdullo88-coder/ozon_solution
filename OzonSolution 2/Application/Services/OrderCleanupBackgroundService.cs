using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Ozon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class OrderCleanupBackgroundService : BackgroundService
    {
        private ILogger<OrderCleanupBackgroundService> logger;

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            throw new NotImplementedException();
        }

        private async Task LogCancelledOrdersToFile(System.Collections.Generic.List<Order> orders, CancellationToken stoppingToken)
        {
            var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
            var logFilePath = Path.Combine(logDirectory, "orders_cleanup.txt");


            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            using (var writer = new StreamWriter(logFilePath, append: true))
            {
                foreach (var order in orders)
                {
                    stoppingToken.ThrowIfCancellationRequested();

                    var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Order ID: {order.Id}, " +
                                 $"Created: {order.CreatedAt:yyyy-MM-dd}, " +
                                 $"User: {order.UserId}, " +
                                 $"Amount: {order.TotalAmount:C}";

                    await writer.WriteLineAsync(logEntry);
                    await Task.Delay(100, stoppingToken);
                }
            }

            logger.LogInformation("Order cleanup log saved to: {filePath}", logFilePath);

        }
    }
}


