using System.ComponentModel.DataAnnotations;

namespace ProductAPI.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    [Required]
    public string Category { get; set; } = "";

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Required]
    [Url]
    public string Thumbnail { get; set; } = "";
}