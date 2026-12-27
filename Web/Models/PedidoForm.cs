using System.ComponentModel.DataAnnotations;
using Dominio;

namespace Web.Models;

public class PedidoForm
{
    [Required(ErrorMessage = "Seleccione al menos un producto")]
    [MinLength(1, ErrorMessage = "Mínimo un producto")]
    public List<LineaPedidoForm> Lineas { get; set; } = new();

    public class LineaPedidoForm
    {
        [Required(ErrorMessage = "Seleccione un producto")]
        public int ProductoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero")]
        [Required(ErrorMessage = "Ingrese una cantidad")]
        public int Cantidad { get; set; }
    }
}