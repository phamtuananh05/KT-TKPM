using BankApp.Events;

namespace BankApp.Services
{
    public class AnalyticService
    {
        private double _totalDeposited = 0;
        private double _totalWithdrew = 0;
        private double _totalTransferred = 0;
        private int _totalAccount = 0;

        public AnalyticService(EventBus bus)
        {
            bus.Subscribe<AccountCreatedEvent>(AccountCreatedHandler);
            bus.Subscribe<AccountDepositedEvent>(DepositedHandler);
            bus.Subscribe<AccountWithdrewEvent>(WithdrewHandler);
            bus.Subscribe<TransferMoneyEvent>(TransferHandler);
        }

        private void AccountCreatedHandler(AccountCreatedEvent @event)
        {
            _totalAccount++;
            Log();
        }

        private void DepositedHandler(AccountDepositedEvent @event)
        {
            _totalDeposited += @event.amount;
            Log();
        }

        private void WithdrewHandler(AccountWithdrewEvent @event)
        {
            _totalWithdrew += @event.amount;
            Log();
        }

        private void TransferHandler(TransferMoneyEvent @event)
        {
            _totalTransferred += @event.amount;
            Log();
        }

        private void Log()
        {
            Console.WriteLine($"{DateTime.Now} [Analytic Service]");
            Console.WriteLine($"- Total Deposited: {_totalDeposited}");
            Console.WriteLine($"- Total Withdrew: {_totalWithdrew}");
            Console.WriteLine($"- Total Transferred: {_totalTransferred}");
            Console.WriteLine($"- Total Account: {_totalAccount}");
        }
    }
}