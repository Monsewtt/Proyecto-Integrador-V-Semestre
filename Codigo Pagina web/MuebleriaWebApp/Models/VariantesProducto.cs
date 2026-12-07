using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Variantes_Producto")]
[Index("Sku", Name = "UQ__Variante__DDDF4BE734283134", IsUnique = true)]
public partial class VariantesProducto
{
    [Key]
    [Column("variante_id")]
    public int VarianteId { get; set; }

    [Column("producto_id")]
    public int ProductoId { get; set; }

    [Column("color_id")]
    public int? ColorId { get; set; }

    [Column("acabado_id")]
    public int? AcabadoId { get; set; }

    [Column("estilo_id")]
    public int? EstiloId { get; set; }

    [Column("sku")]
    [StringLength(50)]
    public string Sku { get; set; } = null!;

    [Column("precio_adicional", TypeName = "decimal(12, 2)")]
    public decimal? PrecioAdicional { get; set; }

    [Column("estado")]
    [StringLength(20)]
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

    [ForeignKey("AcabadoId")]
    [InverseProperty("VariantesProductos")]
    public virtual Acabado? Acabado { get; set; }

    [ForeignKey("ColorId")]
    [InverseProperty("VariantesProductos")]
    public virtual Colore? Color { get; set; }

    [InverseProperty("Variante")]
    public virtual ICollection<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();

    [InverseProperty("Variante")]
    public virtual ICollection<DetalleCotizacion> DetalleCotizacions { get; set; } = new List<DetalleCotizacion>();

    [InverseProperty("Variante")]
    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    [ForeignKey("EstiloId")]
    [InverseProperty("VariantesProductos")]
    public virtual Estilo? Estilo { get; set; }

    [ForeignKey("IdUserCreate")]
    [InverseProperty("VariantesProductoIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("VariantesProductoIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("VariantesProductoIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("Variante")]
    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();

    [ForeignKey("ProductoId")]
    [InverseProperty("VariantesProductos")]
    public virtual Producto Producto { get; set; } = null!;
}
