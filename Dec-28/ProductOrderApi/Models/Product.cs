using System.Text.Json.Serialization;

namespace ProductOrderApi.Models;

public class Product
{
    public int ID { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    [JsonIgnore]
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}