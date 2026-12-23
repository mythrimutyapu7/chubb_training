namespace AdvancedAssignment;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public int Price { get; set; }
    public int Quantity { get; set; }

    public Product(int id, string name, string category, int price, int quantity)
    {
        Id = id;
        Name = name;
        Category = category;
        Price = price;
        Quantity = quantity;
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"{Id} {Name} {Category} {Price} {Quantity}");
    }
}