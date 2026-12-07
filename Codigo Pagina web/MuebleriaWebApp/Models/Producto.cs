using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Producto
{
    [Key]
    [Column("producto_id")]
    public int ProductoId { get; set; }

    [Column("categoria_id")]
    public int CategoriaId { get; set; }

    [Column("subcategoria_id")]
    public int? SubcategoriaId { get; set; }

    [Column("marca_id")]
    public int MarcaId { get; set; }

    [Column("modelo_id")]
    public int? ModeloId { get; set; }

    [Column("nombre")]
    [StringLength(120)]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Column("precio_venta", TypeName = "decimal(12, 2)")]
    public decimal PrecioVenta { get; set; }

    [Column("costo_compra", TypeName = "decimal(12, 2)")]
    public decimal? CostoCompra { get; set; }

    [Column("garantia_meses")]
    public int? GarantiaMeses { get; set; }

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

    [ForeignKey("CategoriaId")]
    [InverseProperty("Productos")]
    public virtual CategoriasProducto Categoria { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("ProductoIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("ProductoIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("ProductoIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("Producto")]
    public virtual ICollection<ImagenesProducto> ImagenesProductos { get; set; } = new List<ImagenesProducto>();

    [ForeignKey("MarcaId")]
    [InverseProperty("Productos")]
    public virtual Marca Marca { get; set; } = null!;

    [ForeignKey("ModeloId")]
    [InverseProperty("Productos")]
    public virtual Modelo? Modelo { get; set; }

    [InverseProperty("Producto")]
    public virtual ICollection<ProductoDescuento> ProductoDescuentos { get; set; } = new List<ProductoDescuento>();

    [InverseProperty("Producto")]
    public virtual ICollection<ProductoMaterial> ProductoMaterials { get; set; } = new List<ProductoMaterial>();

    [ForeignKey("SubcategoriaId")]
    [InverseProperty("Productos")]
    public virtual SubcategoriasProducto? Subcategoria { get; set; }

    [InverseProperty("Producto")]
    public virtual ICollection<VariantesProducto> VariantesProductos { get; set; } = new List<VariantesProducto>();
}
