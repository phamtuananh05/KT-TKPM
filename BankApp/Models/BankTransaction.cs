using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Models
{
    public class BankTransaction
    {
        public int Id { get; set; }

        public string? FromAccountId { get; set; }

        public string? ToAccountId { get; set; }

        public double Amount { get; set; }

        public string Type { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}