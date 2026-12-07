using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Inventario")]
[Index("AlmacenId", "VarianteId", Name = "Inventario_index_2", IsUnique = true)]
public partial class Inventario
{
    [Key]
    [Column("inventario_id")]
    public int InventarioId { get; set; }

    [Column("almacen_id")]
    public int AlmacenId { get; set; }

    [Column("ubicacion_id")]
    public int? UbicacionId { get; set; }

    [Column("variante_id")]
    public int VarianteId { get; set; }

    [Column("cantidad_disponible")]
    public int CantidadDisponible { get; set; }

    [Column("cantidad_reservada")]
    public int CantidadReservada { get; set; }

    [Column("stock_minimo")]
    public int StockMinimo { get; set; }

    [Column("ultima_actualizacion", TypeName = "datetime")]
    public DateTime? UltimaActualizacion { get; set; }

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

    [ForeignKey("AlmacenId")]
    [InverseProperty("Inventarios")]
    public virtual Almacene Almacen { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("InventarioIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("InventarioIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("InventarioIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("Inventario")]
    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    [ForeignKey("UbicacionId")]
    [InverseProperty("Inventarios")]
    public virtual UbicacionesAlmacen? Ubicacion { get; set; }

    [ForeignKey("VarianteId")]
    [InverseProperty("Inventarios")]
    public virtual VariantesProducto Variante { get; set; } = null!;
}
