using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinCore.Models
{
    public class Persons
    {
        [Key]
        [Column("code")]
        public int code { get; set; }

        [Required]
        public string name { get; set; } = string.Empty;
        public string surname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter valid ID")]
        [StringLength(13, MinimumLength = 13, ErrorMessage = "ID Number should be 13 digits")]
        [Display(Name = "ID Number")]
        public string id_number { get; set; } = string.Empty;
        public virtual ICollection<Accounts> Account { get; set; } = [];

        public bool IsDeleted { get; set; } 
        public DateTime? DeletedAt { get; set; }



    }
}
