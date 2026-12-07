using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[PrimaryKey("ProductoId", "MaterialId")]
[Table("Producto_Material")]
public partial class ProductoMaterial
{
    [Key]
    [Column("producto_id")]
    public int ProductoId { get; set; }

    [Key]
    [Column("material_id")]
    public int MaterialId { get; set; }

    [Column("porcentaje", TypeName = "decimal(5, 2)")]
    public decimal? Porcentaje { get; set; }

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

    [ForeignKey("IdUserCreate")]
    [InverseProperty("ProductoMaterialIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("ProductoMaterialIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("ProductoMaterialIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("MaterialId")]
    [InverseProperty("ProductoMaterials")]
    public virtual Materiale Material { get; set; } = null!;

    [ForeignKey("ProductoId")]
    [InverseProperty("ProductoMaterials")]
    public virtual Producto Producto { get; set; } = null!;
}
