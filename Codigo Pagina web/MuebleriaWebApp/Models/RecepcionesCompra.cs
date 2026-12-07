using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Recepciones_Compra")]
public partial class RecepcionesCompra
{
    [Key]
    [Column("recepcion_id")]
    public int RecepcionId { get; set; }

    [Column("compra_id")]
    public int CompraId { get; set; }

    [Column("empleado_id")]
    public int EmpleadoId { get; set; }

    [Column("fecha_recepcion", TypeName = "datetime")]
    public DateTime FechaRecepcion { get; set; }

    [Column("observaciones")]
    [StringLength(250)]
    public string? Observaciones { get; set; }

    [Column("estado")]
    [StringLength(30)]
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

    [ForeignKey("CompraId")]
    [InverseProperty("RecepcionesCompras")]
    public virtual Compra Compra { get; set; } = null!;

    [InverseProperty("Recepcion")]
    public virtual ICollection<DetalleRecepcion> DetalleRecepcions { get; set; } = new List<DetalleRecepcion>();

    [ForeignKey("EmpleadoId")]
    [InverseProperty("RecepcionesCompras")]
    public virtual Empleado Empleado { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("RecepcionesCompraIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("RecepcionesCompraIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("RecepcionesCompraIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }
}
