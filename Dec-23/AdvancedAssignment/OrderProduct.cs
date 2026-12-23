namespace OrderProcessing;

class Product
{
    public int AvailableStock { get; private set; } = 20;

    public void Purchase(int quantity)
    {
        if(quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero");
        }

        if(quantity > AvailableStock)
        {
            throw new InsufficientStockException("Insufficient stock available");
        }

        AvailableStock -= quantity;

        Console.WriteLine("Order placed successfully");
        Console.WriteLine("Remaining stock: " + AvailableStock);
    }
}