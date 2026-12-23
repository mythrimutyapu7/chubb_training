namespace OrderProcessing;

class InsufficientStockException : Exception
{
    public InsufficientStockException(string message) : base(message)
    {
    }
}