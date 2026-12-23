using CollectionAssignment;
class Program
{
    public static void Main(string[] args)
    {
        List<Product> products=new List<Product>()
        {
            new Product(101,"Laptop",55000,10),
            new Product(102,"Mouse",800,25),
            new Product(103,"Keyboard",1500,15),
            new Product(104,"Monitor",1200,3),
            new Product(105,"Wencam",3000,2)
        };
        Product newProd=new Product(106,"Headphones",1000,10);
        if(products.Exists(p=> newProd.Id == p.Id))
        {
            Console.WriteLine("Product already exists");
        }
        else
        {
            products.Add(newProd);
            Console.WriteLine("New product added");
        }

        Console.WriteLine(products.Exists(p=>p.Id==102));

        products.RemoveAll(p => p.Id == 103);

        Product update=products.Find(p=> p.Id==102);
        update.Quantity=40;
        Console.WriteLine("Quantity updated");


        Console.WriteLine("Below 5");
        foreach(Product p in products)
        {
            if (p.Quantity < 5)
            {
               p.DisplayDetails();
            }
        }

        int inventoryValue=0;
        foreach(Product p in products)
        {
            inventoryValue+=p.Quantity*p.Price;
        }
        Console.WriteLine("Total inventory value: "+inventoryValue);

        Product expensive=products.MaxBy(p=>p.Price);
        Console.WriteLine("Expensive product: ");
        expensive.DisplayDetails();

    }
}
