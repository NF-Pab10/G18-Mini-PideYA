using Microsoft.AspNetCore.Mvc;
using Negocio;
using Web.Models;
using Dominio;

namespace Web.Controllers;

public class PedidosController : Controller
{
    private readonly PedidoService _service;
    public PedidosController(PedidoService service) => _service = service;

    public async Task<IActionResult> Index()
    {
        var pedidos = await _service.ListarAsync();
        return View(pedidos);
    }

    public IActionResult Crear()
    {
        ViewData["Productos"] = new List<object>
        {
            new { id = 1, nombre = "Café", precio = 2.50m },
            new { id = 2, nombre = "Sándwich", precio = 4.00m }
        };
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Crear(PedidoForm form)
    {
        if (!ModelState.IsValid) return View(form);

        var pedido = new Pedido
        {
            Lineas = form.Lineas.Select(l => new LineaPedido
            {
                ProductoId = l.ProductoId,
                Cantidad = l.Cantidad
            }).ToList()
        };

        await _service.CrearAsync(pedido);
        return RedirectToAction("Index");
    }
}