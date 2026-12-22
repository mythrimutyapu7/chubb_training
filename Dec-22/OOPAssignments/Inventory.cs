namespace OOPAssignments;


public class Inventory
{
    public int ItemId { get; set; }
    public string ItemName { get; set; }
    private int availableQuantity=100;
    public int AvailableQuantity
    {
        get
        {
            return availableQuantity;
        }
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Negative or zero quantity not allowed");
        }
        else
            availableQuantity+=quantity;
    }
    public void RemoveStock(int quantity)
    {
        if (quantity > availableQuantity)
        {
            Console.WriteLine("Negative stock");
        }
        else if (quantity <= 0)
        {
            Console.WriteLine("Negative or zero quantity not allowed");
        }
        else
            availableQuantity-=quantity;
    }
    public void DisplayStock()
    {
        Console.WriteLine("Stock Available "+availableQuantity);
    }
}
