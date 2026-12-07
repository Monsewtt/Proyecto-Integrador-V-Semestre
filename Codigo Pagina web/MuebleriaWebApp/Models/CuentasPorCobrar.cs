using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Cuentas_Por_Cobrar")]
[Index("VentaId", Name = "UQ__Cuentas___B13508084393C332", IsUnique = true)]
public partial class CuentasPorCobrar
{
    [Key]
    [Column("cuenta_id")]
    public int CuentaId { get; set; }

    [Column("venta_id")]
    public int VentaId { get; set; }

    [Column("fecha_vencimiento")]
    public DateOnly? FechaVencimiento { get; set; }

    [Column("monto_total", TypeName = "decimal(12, 2)")]
    public decimal MontoTotal { get; set; }

    [Column("monto_pagado", TypeName = "decimal(12, 2)")]
    public decimal MontoPagado { get; set; }

    [Column("saldo_pendiente", TypeName = "decimal(12, 2)")]
    public decimal SaldoPendiente { get; set; }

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

    [ForeignKey("IdUserCreate")]
    [InverseProperty("CuentasPorCobrarIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("CuentasPorCobrarIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("CuentasPorCobrarIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("VentaId")]
    [InverseProperty("CuentasPorCobrar")]
    public virtual Venta Venta { get; set; } = null!;
}
