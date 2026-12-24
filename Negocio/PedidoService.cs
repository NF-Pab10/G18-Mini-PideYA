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
}