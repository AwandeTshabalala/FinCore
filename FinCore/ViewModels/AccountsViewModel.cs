using FinCore.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinCore.ViewModels
{
    public class AccountsViewModel
    {
        public List<Accounts> Accounts { get; set; } = new List<Accounts>();
        public List<Transactions> Transactions { get; set; }
        
        [ForeignKey("person_code")]
        public Persons Persons { get; set; } = new Persons();

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int code { get; set; }
        
        [Column("person_code")]
        public int person_code { get; set; }

        [Required]
        public string account_number { get; set; } = string.Empty;
        [Required]
        public decimal outstanding_balance { get; set; }
        public bool is_active { get; set; } = true;

        public decimal TotalOutstandingBalance => Accounts?.Sum(a => a.outstanding_balance) ?? 0;

        public bool IsDeleted { get; set; }
        public DateTime DeletedAt { get; set; }


        public decimal TotalCredits { get; set; }
        public decimal TotalDebits { get; set; }
    }
}
