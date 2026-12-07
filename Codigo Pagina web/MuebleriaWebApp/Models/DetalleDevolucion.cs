using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Detalle_Devolucion")]
public partial class DetalleDevolucion
{
    [Key]
    [Column("detalle_devolucion_id")]
    public int DetalleDevolucionId { get; set; }

    [Column("devolucion_id")]
    public int DevolucionId { get; set; }

    [Column("detalle_venta_id")]
    public int DetalleVentaId { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("motivo")]
    [StringLength(200)]
    public string? Motivo { get; set; }

    [Column("condicion_producto")]
    [StringLength(50)]
    public string? CondicionProducto { get; set; }

    [Column("reembolso", TypeName = "decimal(12, 2)")]
    public decimal? Reembolso { get; set; }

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

    [ForeignKey("DetalleVentaId")]
    [InverseProperty("DetalleDevolucions")]
    public virtual DetalleVentum DetalleVenta { get; set; } = null!;

    [ForeignKey("DevolucionId")]
    [InverseProperty("DetalleDevolucions")]
    public virtual Devolucione Devolucion { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("DetalleDevolucionIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("DetalleDevolucionIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("DetalleDevolucionIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }
}
