using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Index("VentaId", Name = "UQ__Facturas__B1350808173358EF", IsUnique = true)]
[Index("Folio", Name = "UQ__Facturas__E8F12C9FE905A140", IsUnique = true)]
public partial class Factura
{
    [Key]
    [Column("factura_id")]
    public int FacturaId { get; set; }

    [Column("venta_id")]
    public int VentaId { get; set; }

    [Column("folio")]
    [StringLength(50)]
    public string Folio { get; set; } = null!;

    [Column("fecha_emision", TypeName = "datetime")]
    public DateTime FechaEmision { get; set; }

    [Column("subtotal", TypeName = "decimal(12, 2)")]
    public decimal Subtotal { get; set; }

    [Column("impuesto", TypeName = "decimal(12, 2)")]
    public decimal Impuesto { get; set; }

    [Column("total", TypeName = "decimal(12, 2)")]
    public decimal Total { get; set; }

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
    [InverseProperty("FacturaIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("FacturaIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("FacturaIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("VentaId")]
    [InverseProperty("Factura")]
    public virtual Venta Venta { get; set; } = null!;
}
