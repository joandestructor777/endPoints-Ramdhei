using expensesBackend.Data;
using expensesBackend.Model;
using expensesBackend.DTOs;

namespace expensesBackend.Repository
{
    public class ExpenseRepository
    {
        private readonly AppDbContext _context;
        public ExpenseRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Expense> GetAll()
        {
            return _context.Expenses.ToList();
        }

        public Expense CreateExpense(Expense expense)
        {
            _context.Expenses.Add(expense);
            _context.SaveChanges();
            return expense;
        }

        public Expense UpdateExpense(int id,UpdateExpenseDto data)
            {
                var expenseFound = _context.Expenses.FirstOrDefault(e => e.Id == id);
                if (expenseFound != null) {
                    expenseFound.Description = data.Description;
                    expenseFound.Amount = data.Amount;
                    expenseFound.Date = data.Date;
                    expenseFound.Category = data.Category;

                    _context.SaveChanges();
                    return expenseFound;    
                }
                return null; 
        }

        public Expense DeleteExpense(int id)
        {
            var expenseFound = _context.Expenses.FirstOrDefault(e => e.Id == id);
            if(expenseFound != null)
            {
                _context.Expenses.Remove(expenseFound);
                _context.SaveChanges();
                return expenseFound;
            }
            return null;
        }
    }
}
