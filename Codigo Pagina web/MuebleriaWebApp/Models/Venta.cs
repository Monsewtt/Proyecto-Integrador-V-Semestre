using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Venta
{
    [Key]
    [Column("venta_id")]
    public int VentaId { get; set; }

    [Column("cliente_id")]
    public int ClienteId { get; set; }

    [Column("empleado_id")]
    public int EmpleadoId { get; set; }

    [Column("sucursal_id")]
    public int SucursalId { get; set; }

    [Column("fecha_venta", TypeName = "datetime")]
    public DateTime FechaVenta { get; set; }

    [Column("subtotal", TypeName = "decimal(12, 2)")]
    public decimal Subtotal { get; set; }

    [Column("descuento", TypeName = "decimal(12, 2)")]
    public decimal? Descuento { get; set; }

    [Column("impuesto", TypeName = "decimal(12, 2)")]
    public decimal? Impuesto { get; set; }

    [Column("total", TypeName = "decimal(12, 2)")]
    public decimal Total { get; set; }

    [Column("estado")]
    [StringLength(30)]
    public string Estado { get; set; } = null!;

    [Column("idUserCreate")]
    public int? IdUserCreate { get; set; }

    [Column("dateCreate")]
    [Precision(0)]
    public DateTimeOffset DateCreate { get; set; }

    [Column("idUserUpdate")]
    public int? IdUserUpdate { get; set; }

    [Column("dateUpdate")]
    [Precision(0)]
    public DateTimeOffset? DateUpdate { get; set; }

    [Column("idUserDelete")]
    public int? IdUserDelete { get; set; }

    [Column("dateDelete")]
    [Precision(0)]
    public DateTimeOffset? DateDelete { get; set; }

    [Column("isActive")]
    public bool IsActive { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("Venta")]
    public virtual Cliente Cliente { get; set; } = null!;

    [InverseProperty("Venta")]
    public virtual CuentasPorCobrar? CuentasPorCobrar { get; set; }

    [InverseProperty("Venta")]
    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    [InverseProperty("Venta")]
    public virtual ICollection<Devolucione> Devoluciones { get; set; } = new List<Devolucione>();

    [ForeignKey("EmpleadoId")]
    [InverseProperty("Venta")]
    public virtual Empleado Empleado { get; set; } = null!;

    [InverseProperty("Venta")]
    public virtual ICollection<Envio> Envios { get; set; } = new List<Envio>();

    [InverseProperty("Venta")]
    public virtual Factura? Factura { get; set; }

    [ForeignKey("IdUserCreate")]
    [InverseProperty("VentaIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("VentaIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("VentaIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("Venta")]
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    [ForeignKey("SucursalId")]
    [InverseProperty("Venta")]
    public virtual Sucursale Sucursal { get; set; } = null!;
}
