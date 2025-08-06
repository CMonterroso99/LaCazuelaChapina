namespace LaCazuelaChapina.Api.Models
{
    public class Combo : Product
    {
       
     public required string Nombre { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public List<Tamal> Tamales { get; set; } = new List<Tamal>();
        public List<Bebida> Bebidas { get; set; } = new List<Bebida>();
    }
}
