public class Bebida
{
    public int Id { get; set; }
    public required string Tipo { get; set; } // elote, cacao, etc.
    public required string Endulzante { get; set; } // miel, panela, etc.
    public string? Topping { get; set; } // malvaviscos, etc. (opcional)
    public required string Tamaño { get; set; } // 12oz o 1L
}