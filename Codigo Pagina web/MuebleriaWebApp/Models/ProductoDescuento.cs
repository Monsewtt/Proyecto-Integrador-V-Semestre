using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[PrimaryKey("ProductoId", "DescuentoId")]
[Table("Producto_Descuento")]
public partial class ProductoDescuento
{
    [Key]
    [Column("producto_id")]
    public int ProductoId { get; set; }

    [Key]
    [Column("descuento_id")]
    public int DescuentoId { get; set; }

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

    [ForeignKey("DescuentoId")]
    [InverseProperty("ProductoDescuentos")]
    public virtual Descuento Descuento { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("ProductoDescuentoIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("ProductoDescuentoIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("ProductoDescuentoIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("ProductoId")]
    [InverseProperty("ProductoDescuentos")]
    public virtual Producto Producto { get; set; } = null!;
}
