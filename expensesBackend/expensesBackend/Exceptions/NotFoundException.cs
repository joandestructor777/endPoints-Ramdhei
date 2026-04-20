namespace expensesBackend.Exceptions
{
    public class NotFoundException : BaseExceptions
    {
        public NotFoundException(string message): base(message, 404){}
    }
}
