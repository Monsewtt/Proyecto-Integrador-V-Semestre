using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Imagenes_Producto")]
public partial class ImagenesProducto
{
    [Key]
    [Column("imagen_id")]
    public int ImagenId { get; set; }

    [Column("producto_id")]
    public int ProductoId { get; set; }

    [Column("ruta_imagen")]
    [StringLength(255)]
    public string RutaImagen { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(150)]
    public string? Descripcion { get; set; }

    [Column("imagen_principal")]
    public bool ImagenPrincipal { get; set; }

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
    [InverseProperty("ImagenesProductoIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("ImagenesProductoIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("ImagenesProductoIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("ProductoId")]
    [InverseProperty("ImagenesProductos")]
    public virtual Producto Producto { get; set; } = null!;
}
