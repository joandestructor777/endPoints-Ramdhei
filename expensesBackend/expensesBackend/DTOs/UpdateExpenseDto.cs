
namespace expensesBackend.DTOs
{
    public class UpdateExpenseDto
    {
        public required string Description { get; set; }
        public int Amount { get; set; }
        public DateOnly Date {  get; set; }
        public required string Category { get; set; }
    }
}
