using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Datos;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<LineaPedido> LineasPedido => Set<LineaPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Café", Precio = 2.50m },
            new Producto { Id = 2, Nombre = "Sándwich", Precio = 4.00m }
        );
    }
}