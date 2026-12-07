using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Subcategorias_Producto")]
[Index("CategoriaId", "Nombre", Name = "Subcategorias_Producto_index_0", IsUnique = true)]
public partial class SubcategoriasProducto
{
    [Key]
    [Column("subcategoria_id")]
    public int SubcategoriaId { get; set; }

    [Column("categoria_id")]
    public int CategoriaId { get; set; }

    [Column("nombre")]
    [StringLength(80)]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(200)]
    public string? Descripcion { get; set; }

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

    [ForeignKey("CategoriaId")]
    [InverseProperty("SubcategoriasProductos")]
    public virtual CategoriasProducto Categoria { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("SubcategoriasProductoIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("SubcategoriasProductoIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("SubcategoriasProductoIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("Subcategoria")]
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
