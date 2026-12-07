using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Ubicaciones_Almacen")]
[Index("AlmacenId", "Codigo", Name = "Ubicaciones_Almacen_index_1", IsUnique = true)]
public partial class UbicacionesAlmacen
{
    [Key]
    [Column("ubicacion_id")]
    public int UbicacionId { get; set; }

    [Column("almacen_id")]
    public int AlmacenId { get; set; }

    [Column("codigo")]
    [StringLength(30)]
    public string Codigo { get; set; } = null!;

    [Column("zona")]
    [StringLength(50)]
    public string? Zona { get; set; }

    [Column("pasillo")]
    [StringLength(30)]
    public string? Pasillo { get; set; }

    [Column("estante")]
    [StringLength(30)]
    public string? Estante { get; set; }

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
    [InverseProperty("UbicacionesAlmacens")]
    public virtual Almacene Almacen { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("UbicacionesAlmacenIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("UbicacionesAlmacenIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("UbicacionesAlmacenIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("Ubicacion")]
    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();
}
