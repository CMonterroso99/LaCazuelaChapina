using Microsoft.EntityFrameworkCore;
using LaCazuelaChapina.Api.Models;

namespace LaCazuelaChapina.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Tamal> Tamales { get; set; }       // <--- Agregado
    public DbSet<Bebida> Bebidas { get; set; }
    public DbSet<Combo> Combos { get; set; } 
}
