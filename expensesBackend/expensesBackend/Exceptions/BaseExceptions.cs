namespace expensesBackend.Exceptions
{
    public class BaseExceptions : Exception
    {
        public int StatusCode { get; }

        public BaseExceptions(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
