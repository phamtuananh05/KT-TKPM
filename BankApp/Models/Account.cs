using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Models
{
    public class Account
    {
        public string Id { get; set; } = string.Empty;

        public string Owner { get; set; } = string.Empty;

        public double Balance { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}