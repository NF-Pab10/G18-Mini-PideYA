using Microsoft.AspNetCore.Mvc;
using Negocio;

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
}