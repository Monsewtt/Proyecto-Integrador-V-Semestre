using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Detalle_Recepcion")]
public partial class DetalleRecepcion
{
    [Key]
    [Column("detalle_recepcion_id")]
    public int DetalleRecepcionId { get; set; }

    [Column("recepcion_id")]
    public int RecepcionId { get; set; }

    [Column("detalle_compra_id")]
    public int DetalleCompraId { get; set; }

    [Column("cantidad_recibida")]
    public int CantidadRecibida { get; set; }

    [Column("cantidad_danada")]
    public int CantidadDanada { get; set; }

    [Column("observaciones")]
    [StringLength(200)]
    public string? Observaciones { get; set; }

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

    [ForeignKey("DetalleCompraId")]
    [InverseProperty("DetalleRecepcions")]
    public virtual DetalleCompra DetalleCompra { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("DetalleRecepcionIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("DetalleRecepcionIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("DetalleRecepcionIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("RecepcionId")]
    [InverseProperty("DetalleRecepcions")]
    public virtual RecepcionesCompra Recepcion { get; set; } = null!;
}
