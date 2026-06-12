using FinCore.Models;
using System.ComponentModel.DataAnnotations;

namespace FinCore.ViewModels
{
    public class TransactionsViewModel
    {
        public List<Transactions> Transactions { get; set; } = new List<Transactions>();

        public int code { get; set; }

        [Required]
        public int? account_code { get; set; }

        [Required]
        public DateTime transaction_date { get; set; } = DateTime.UtcNow;
        [Required]
        public DateTime capture_date { get; set; } = DateTime.UtcNow;
        [Required]
        public decimal amount { get; set; }

        [Required]
        public string description { get; set; } = string.Empty;
        public string transaction_type { get; set; }

        public decimal TotalCredits { get; set; }
        public decimal TotalDebits { get; set; }
    }
}
