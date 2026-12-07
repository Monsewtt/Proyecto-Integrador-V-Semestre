using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Detalle_Venta")]
public partial class DetalleVentum
{
    [Key]
    [Column("detalle_venta_id")]
    public int DetalleVentaId { get; set; }

    [Column("venta_id")]
    public int VentaId { get; set; }

    [Column("variante_id")]
    public int VarianteId { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("precio_unitario", TypeName = "decimal(12, 2)")]
    public decimal PrecioUnitario { get; set; }

    [Column("descuento", TypeName = "decimal(12, 2)")]
    public decimal? Descuento { get; set; }

    [Column("subtotal", TypeName = "decimal(12, 2)")]
    public decimal Subtotal { get; set; }

    [Column("impuesto_id")]
    public int? ImpuestoId { get; set; }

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

    [InverseProperty("DetalleVenta")]
    public virtual ICollection<DetalleDevolucion> DetalleDevolucions { get; set; } = new List<DetalleDevolucion>();

    [InverseProperty("DetalleVenta")]
    public virtual ICollection<DetalleEnvio> DetalleEnvios { get; set; } = new List<DetalleEnvio>();

    [ForeignKey("IdUserCreate")]
    [InverseProperty("DetalleVentumIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("DetalleVentumIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("DetalleVentumIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("ImpuestoId")]
    [InverseProperty("DetalleVenta")]
    public virtual Impuesto? Impuesto { get; set; }

    [ForeignKey("VarianteId")]
    [InverseProperty("DetalleVenta")]
    public virtual VariantesProducto Variante { get; set; } = null!;

    [ForeignKey("VentaId")]
    [InverseProperty("DetalleVenta")]
    public virtual Venta Venta { get; set; } = null!;
}
