using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Detalle_Cotizacion")]
public partial class DetalleCotizacion
{
    [Key]
    [Column("detalle_cotizacion_id")]
    public int DetalleCotizacionId { get; set; }

    [Column("cotizacion_id")]
    public int CotizacionId { get; set; }

    [Column("variante_id")]
    public int VarianteId { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("precio_unitario", TypeName = "decimal(12, 2)")]
    public decimal PrecioUnitario { get; set; }

    [Column("subtotal", TypeName = "decimal(12, 2)")]
    public decimal Subtotal { get; set; }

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

    [ForeignKey("CotizacionId")]
    [InverseProperty("DetalleCotizacions")]
    public virtual Cotizacione Cotizacion { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("DetalleCotizacionIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("DetalleCotizacionIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("DetalleCotizacionIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("VarianteId")]
    [InverseProperty("DetalleCotizacions")]
    public virtual VariantesProducto Variante { get; set; } = null!;
}
