using BankApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FraudLogsController : ControllerBase
    {
        private readonly BankDbContext _context;

        public FraudLogsController(BankDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetFraudLogs()
        {
            var fraudLogs = await _context.FraudLogs
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return Ok(fraudLogs);
        }
    }
}