namespace BankApp.Events
{
    public record MoneyWithdrawnEvent(string id, double amount) : IEvent;
}