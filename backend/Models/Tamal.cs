namespace LaCazuelaChapina.Api.Models;

public class Tamal
{
   public int Id { get; set; }
    public required string Masa { get; set; } // maíz, arroz, etc.
    public required string Relleno { get; set; } // pollo, cerdo, rajas, etc.
    public required string Envoltura { get; set; } // hoja de plátano, maíz, etc.
    public required string Picante { get; set; } // suave, medio, picante
    public required int Cantidad { get; set; } // 1, 6 o 12
}
