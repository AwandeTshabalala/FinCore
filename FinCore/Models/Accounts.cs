using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinCore.Models
{
    [Table("Accounts")]
    public class Accounts
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Column("code")]
        public int code { get; set; }

        [Column ("person_code")]
        public int person_code { get; set; }

        [Required]
        public string account_number { get; set; } = string.Empty;
        [Required]
        public decimal outstanding_balance { get; set; }
        public bool is_active { get; set; } = true;

        public Persons? Persons { get; set; }
        public ICollection<Transactions> Transactions { get; set; } = [];

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        [NotMapped]
        public decimal TotalCredits { get; set; }

        [NotMapped]
        public decimal TotalDebits { get; set; }

    }
}
