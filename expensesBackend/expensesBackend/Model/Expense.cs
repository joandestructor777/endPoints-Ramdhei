namespace expensesBackend.Model
{
    public class Expense
    {
        public int Id { get; set; }
        public required string Description { get; set; }
        public int Amount { get; set; }
        public DateOnly Date { get; set; }
        public required string Category { get; set; }
    }
}
