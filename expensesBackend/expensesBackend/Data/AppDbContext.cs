using expensesBackend.Model;
using Microsoft.EntityFrameworkCore;

namespace expensesBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Expense> Expenses { get; set; } 
    }
}
