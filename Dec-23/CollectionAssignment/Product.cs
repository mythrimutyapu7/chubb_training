namespace CollectionAssignment;

// Id
// Name
// Price
// Quantity
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public int Quantity { get; set; }

    public Product(int id,string name, int price, int quantity)
    {
        Id=id;
        Name=name;
        Price=price;
        Quantity=quantity;
    }

     public void DisplayDetails()
    {
        Console.WriteLine($"{Id} | {Name} | {Price} | {Quantity}");
    }
}
