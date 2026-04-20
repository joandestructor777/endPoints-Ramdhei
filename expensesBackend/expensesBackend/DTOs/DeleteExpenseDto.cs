namespace expensesBackend.DTOs
{
    public class DeleteExpenseDto
    {
        public required string Description { get; set; }
        public int Amount { get; set; }
        public required string Category { get; set; }
    }
}
