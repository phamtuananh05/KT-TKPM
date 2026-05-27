using BankApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly AccountService _accountService;

        public AccountsController(AccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAccounts()
        {
            var accounts = await _accountService.GetAllAccounts();
            return Ok(accounts);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateAccount(CreateAccountRequest request)
        {
            try
            {
                var account = await _accountService.CreateAccount(request.Id, request.Owner);
                return Ok(account);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit(DepositRequest request)
        {
            try
            {
                var account = await _accountService.Deposit(request.Id, request.Amount);
                return Ok(account);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw(WithdrawRequest request)
        {
            try
            {
                var account = await _accountService.Withdraw(request.Id, request.Amount);
                return Ok(account);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer(TransferRequest request)
        {
            try
            {
                await _accountService.Transfer(request.FromAccountId, request.ToAccountId, request.Amount);
                return Ok(new { message = "Transfer money successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class CreateAccountRequest
    {
        public string Id { get; set; } = string.Empty;

        public string Owner { get; set; } = string.Empty;
    }

    public class DepositRequest
    {
        public string Id { get; set; } = string.Empty;

        public double Amount { get; set; }
    }

    public class WithdrawRequest
    {
        public string Id { get; set; } = string.Empty;

        public double Amount { get; set; }
    }

    public class TransferRequest
    {
        public string FromAccountId { get; set; } = string.Empty;

        public string ToAccountId { get; set; } = string.Empty;

        public double Amount { get; set; }
    }
}