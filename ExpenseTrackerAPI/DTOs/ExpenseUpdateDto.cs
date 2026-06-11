namespace ExpenseTrackerAPI.DTOs
{
    public class ExpenseUpdateDto
    {
        public decimal Amount { get; set; }

        public string Category { get; set; }

        public string Notes { get; set; }

        public DateTime Date { get; set; }
    }
}
