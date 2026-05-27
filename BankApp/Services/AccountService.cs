using BankApp.Data;
using BankApp.Events;
using BankApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    public class AccountService
    {
        private readonly BankDbContext _context;
        private readonly EventBus _bus;

        public AccountService(BankDbContext context, EventBus bus)
        {
            _context = context;
            _bus = bus;
        }

        public async Task<List<Account>> GetAllAccounts()
        {
            return await _context.Accounts
                .OrderBy(a => a.Id)
                .ToListAsync();
        }

        public async Task<Account> CreateAccount(string id, string owner)
        {
            var existedAccount = await _context.Accounts.FindAsync(id);

            if (existedAccount != null)
            {
                throw new Exception($"Account {id} already exists.");
            }

            var account = new Account
            {
                Id = id,
                Owner = owner,
                Balance = 0,
                CreatedAt = DateTime.Now
            };

            _context.Accounts.Add(account);

            _context.BankTransactions.Add(new BankTransaction
            {
                ToAccountId = id,
                Amount = 0,
                Type = "CREATE",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            Console.WriteLine($"{DateTime.Now} [Account Service] created account {id} for {owner}");

            _bus.Publish(new AccountCreatedEvent(id, owner));

            return account;
        }

        public async Task<Account> Deposit(string id, double amount)
        {
            if (amount <= 0)
            {
                throw new Exception("Amount must be greater than 0.");
            }

            var account = await _context.Accounts.FindAsync(id);

            if (account == null)
            {
                throw new Exception($"Account {id} not found.");
            }

            account.Balance += amount;

            _context.BankTransactions.Add(new BankTransaction
            {
                ToAccountId = id,
                Amount = amount,
                Type = "DEPOSIT",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            Console.WriteLine($"{DateTime.Now} [Account Service] deposited {amount} to {id}");

            _bus.Publish(new AccountDepositedEvent(id, amount));

            return account;
        }

        public async Task<Account> Withdraw(string id, double amount)
        {
            if (amount <= 0)
            {
                throw new Exception("Amount must be greater than 0.");
            }

            var account = await _context.Accounts.FindAsync(id);

            if (account == null)
            {
                throw new Exception($"Account {id} not found.");
            }

            if (account.Balance < amount)
            {
                throw new Exception("Insufficient balance.");
            }

            account.Balance -= amount;

            _context.BankTransactions.Add(new BankTransaction
            {
                FromAccountId = id,
                Amount = amount,
                Type = "WITHDRAW",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            Console.WriteLine($"{DateTime.Now} [Account Service] withdrew {amount} from {id}");

            _bus.Publish(new AccountWithdrewEvent(id, amount));
            _bus.Publish(new MoneyWithdrawnEvent(id, amount));

            return account;
        }

        public async Task Transfer(string fromAccountId, string toAccountId, double amount)
        {
            if (amount <= 0)
            {
                throw new Exception("Amount must be greater than 0.");
            }

            if (fromAccountId == toAccountId)
            {
                throw new Exception("Cannot transfer money to the same account.");
            }

            var fromAccount = await _context.Accounts.FindAsync(fromAccountId);
            var toAccount = await _context.Accounts.FindAsync(toAccountId);

            if (fromAccount == null)
            {
                throw new Exception($"From account {fromAccountId} not found.");
            }

            if (toAccount == null)
            {
                throw new Exception($"To account {toAccountId} not found.");
            }

            if (fromAccount.Balance < amount)
            {
                throw new Exception("Insufficient balance.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                fromAccount.Balance -= amount;
                toAccount.Balance += amount;

                _context.BankTransactions.Add(new BankTransaction
                {
                    FromAccountId = fromAccountId,
                    ToAccountId = toAccountId,
                    Amount = amount,
                    Type = "TRANSFER",
                    CreatedAt = DateTime.Now
                });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                Console.WriteLine($"{DateTime.Now} [Account Service] transferred {amount} from {fromAccountId} to {toAccountId}");

                _bus.Publish(new TransferMoneyEvent(fromAccountId, toAccountId, amount));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}