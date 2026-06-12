using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinCore.Models
{
    public class Transactions
    {
        [Key]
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

        public string transaction_type { get; set; } = string.Empty;

        public virtual Accounts? Account { get; set; }

    }
}
