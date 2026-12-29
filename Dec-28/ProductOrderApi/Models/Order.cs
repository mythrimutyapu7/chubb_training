namespace ProductOrderApi.Models;

public class Order
{
    public int ID { get; set; }

    public int Quantity { get; set; }

    public DateTime OrderDate { get; set; }
        = DateTime.Now;

    public int ProductId { get; set; }

    public Product? Product { get; set; }
}