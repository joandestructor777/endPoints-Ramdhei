namespace expensesBackend.Exceptions
{
    public class BadRequestException : BaseExceptions
    {
        public BadRequestException(string message) : base(message, 400){}
    }
}
