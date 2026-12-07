using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Movimientos_Inventario")]
public partial class MovimientosInventario
{
    [Key]
    [Column("movimiento_id")]
    public int MovimientoId { get; set; }

    [Column("inventario_id")]
    public int InventarioId { get; set; }

    [Column("tipo_movimiento_id")]
    public int TipoMovimientoId { get; set; }

    [Column("empleado_id")]
    public int EmpleadoId { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("fecha_movimiento", TypeName = "datetime")]
    public DateTime FechaMovimiento { get; set; }

    [Column("motivo")]
    [StringLength(200)]
    public string? Motivo { get; set; }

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

    [ForeignKey("EmpleadoId")]
    [InverseProperty("MovimientosInventarios")]
    public virtual Empleado Empleado { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("MovimientosInventarioIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("MovimientosInventarioIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("MovimientosInventarioIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("InventarioId")]
    [InverseProperty("MovimientosInventarios")]
    public virtual Inventario Inventario { get; set; } = null!;

    [ForeignKey("TipoMovimientoId")]
    [InverseProperty("MovimientosInventarios")]
    public virtual TiposMovimiento TipoMovimiento { get; set; } = null!;
}
