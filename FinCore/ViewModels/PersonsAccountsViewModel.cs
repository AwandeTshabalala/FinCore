using FinCore.Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace FinCore.ViewModels
{
    public class PersonsAccountsViewModel
    {
        public List<Persons> Persons { get; set; } = new List<Persons>();
        public int code { get; set; }

        [Required]
        public string name { get; set; } = string.Empty;

        [Required]
        public string surname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter valid ID")]
        [StringLength(13, MinimumLength = 13, ErrorMessage = "ID Number should be 13 digits")]
        [Display(Name = "ID Number")]
        public string id_number { get; set; } = string.Empty;

        public decimal TotalOutstandingBalance { get; set; }

        public bool IsDeleted { get;set;  }
        public DateTime DeletedAt { get; set; } = DateTime.Now; 

    }
}
