using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Detalle_Compra")]
public partial class DetalleCompra
{
    [Key]
    [Column("detalle_compra_id")]
    public int DetalleCompraId { get; set; }

    [Column("compra_id")]
    public int CompraId { get; set; }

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

    [ForeignKey("CompraId")]
    [InverseProperty("DetalleCompras")]
    public virtual Compra Compra { get; set; } = null!;

    [InverseProperty("DetalleCompra")]
    public virtual ICollection<DetalleRecepcion> DetalleRecepcions { get; set; } = new List<DetalleRecepcion>();

    [ForeignKey("IdUserCreate")]
    [InverseProperty("DetalleCompraIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("DetalleCompraIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("DetalleCompraIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("VarianteId")]
    [InverseProperty("DetalleCompras")]
    public virtual VariantesProducto Variante { get; set; } = null!;
}
