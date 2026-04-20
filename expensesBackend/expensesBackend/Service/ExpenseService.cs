using expensesBackend.Repository;
using expensesBackend.Model;
using expensesBackend.DTOs;
using expensesBackend.Exceptions;

namespace expensesBackend.Service

{
    public class ExpenseService
    {
        private readonly ExpenseRepository _repo;
        public ExpenseService(ExpenseRepository repo)
        {
            _repo = repo;
        }

        public List<Expense> GetAll()
        {
            var expenses = _repo.GetAll();
            if(expenses == null || !expenses.Any())
            {
                throw new NotFoundException("No hay gastos registrados");
            }
            return expenses;
        }

        public Expense CreateExpense(Expense expense)
        {
            if(expense == null)
            {
                throw new BadRequestException("Datos requeridos");
            } 
            if(expense.Amount <= 0)
            {
                throw new BadRequestException("El monto debe ser mayor a 0");
            }
            if (string.IsNullOrWhiteSpace(expense.Description))
            {
                throw new BadRequestException("Descripción obligatoria");
            }

            var created = _repo.CreateExpense(expense);
            return created;
        }

        public Expense UpdateExpense(int id, UpdateExpenseDto data)
        {
            if (data.Amount <= 0)
            {
                throw new BadRequestException("El monto debe ser superior a 0");
            }
            if (string.IsNullOrWhiteSpace(data.Description))
            {
                throw new BadRequestException("La descripción debe ser obligatoria");
            }
            if (data.Date == default)
            {
                throw new BadRequestException("La fecha debe ser obligatoria");
            }

            var updated = _repo.UpdateExpense(id, data);
            if(updated == null)
            {
                throw new NotFoundException("El gasto no existe");
            }
            return updated;
        }

        public DeleteExpenseDto DeleteExpense( int id)
        {
            if(id <= 0)
            {
                throw new BadRequestException("Id inválido");
            }
            var removedExpense = _repo.DeleteExpense(id);
            if(removedExpense == null)
            {
                throw new NotFoundException("No existe el gasto");
            }
            return new DeleteExpenseDto { 
                Description = removedExpense.Description,
                Amount = removedExpense.Amount,
                Category = removedExpense.Category
            };
        }
    }
}
