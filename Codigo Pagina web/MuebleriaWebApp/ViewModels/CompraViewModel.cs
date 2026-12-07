using System.ComponentModel.DataAnnotations;

namespace MuebleriaWebApp.ViewModels
{
    public class CompraViewModel
    {
        public int CompraId { get; set; }

        [Required(ErrorMessage = "Selecciona un proveedor.")]
        public int ProveedorId { get; set; }

        [Required(ErrorMessage = "Selecciona un empleado.")]
        public int EmpleadoId { get; set; }

        [Required(ErrorMessage = "Selecciona un almacén.")]
        public int AlmacenId { get; set; }

        [Required(ErrorMessage = "La fecha de compra es obligatoria.")]
        public DateTime FechaCompra { get; set; } = DateTime.Now;

        public DateOnly? FechaEntregaEstimada { get; set; }

        [Required(ErrorMessage = "Selecciona el estado de la compra.")]
        [StringLength(30)]
        public string Estado { get; set; } = "Pendiente";

        [Range(0, 999999999)]
        public decimal Impuesto { get; set; }

        public List<DetalleCompraViewModel> Detalles { get; set; } = new()
        {
            new DetalleCompraViewModel()
        };
    }

    public class DetalleCompraViewModel
    {
        [Required(ErrorMessage = "Selecciona una variante.")]
        public int VarianteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public int Cantidad { get; set; } = 1;

        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El precio debe ser mayor a cero.")]
        public decimal PrecioUnitario { get; set; }
    }
}