using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Pago
{
    [Key]
    [Column("pago_id")]
    public int PagoId { get; set; }

    [Column("venta_id")]
    public int VentaId { get; set; }

    [Column("metodo_pago_id")]
    public int MetodoPagoId { get; set; }

    [Column("fecha_pago", TypeName = "datetime")]
    public DateTime FechaPago { get; set; }

    [Column("monto", TypeName = "decimal(12, 2)")]
    public decimal Monto { get; set; }

    [Column("referencia")]
    [StringLength(100)]
    public string? Referencia { get; set; }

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
    [InverseProperty("PagoIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("PagoIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("PagoIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("MetodoPagoId")]
    [InverseProperty("Pagos")]
    public virtual MetodosPago MetodoPago { get; set; } = null!;

    [ForeignKey("VentaId")]
    [InverseProperty("Pagos")]
    public virtual Venta Venta { get; set; } = null!;
}
