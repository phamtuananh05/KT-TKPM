using BankApp.Data;
using BankApp.Events;
using BankApp.Models;

namespace BankApp.Services
{
    public class FraudDetectionService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public FraudDetectionService(EventBus bus, IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;

            bus.Subscribe<MoneyWithdrawnEvent>(MoneyWithdrawnHandler);
        }

        private void MoneyWithdrawnHandler(MoneyWithdrawnEvent @event)
        {
            if (@event.amount <= 1000000)
            {
                return;
            }

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<BankDbContext>();

            var fraudLog = new FraudLog
            {
                AccountId = @event.id,
                Amount = @event.amount,
                Message = $"Suspicious transaction detected: withdraw amount {@event.amount} is greater than 1000000.",
                CreatedAt = DateTime.Now
            };

            context.FraudLogs.Add(fraudLog);
            context.SaveChanges();

            Console.WriteLine($"{DateTime.Now} [Fraud Detection Service] Suspicious withdraw detected.");
            Console.WriteLine($"- Account: {@event.id}");
            Console.WriteLine($"- Amount: {@event.amount}");
        }
    }
}