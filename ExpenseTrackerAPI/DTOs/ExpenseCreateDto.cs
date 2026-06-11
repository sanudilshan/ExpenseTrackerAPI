using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerAPI.DTOs
{
    public class ExpenseCreateDto
    {
        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Category { get; set; }

        public string Notes { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}
