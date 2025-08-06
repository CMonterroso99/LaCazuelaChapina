namespace LaCazuelaChapina.Api.Models;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; } // Ej: "Tamales", "Bebidas"
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
