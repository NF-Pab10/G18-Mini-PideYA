using Datos;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Negocio;

public class PedidoService
{
    private readonly AppDbContext _context;
    public PedidoService(AppDbContext context) => _context = context;

    public async Task<List<Pedido>> ListarAsync()
    {
        return await _context.Pedidos
            .Include(p => p.Lineas).ThenInclude(l => l.Producto)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();
    }

    public async Task<Pedido> CrearAsync(Pedido pedido)
    {
        decimal total = 0;
        foreach (var linea in pedido.Lineas)
        {
            var producto = await _context.Productos.FindAsync(linea.ProductoId);
            if (producto != null)
            {
                linea.PrecioUnitario = producto.Precio;
                total += linea.Cantidad * linea.PrecioUnitario;
            }
        }
        pedido.Total = total;
        pedido.Fecha = DateTime.Now;
        pedido.Estado = EstadoPedido.Pendiente;
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
        return pedido;
    }
}