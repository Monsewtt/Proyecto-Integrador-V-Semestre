using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Compra
{
    [Key]
    [Column("compra_id")]
    public int CompraId { get; set; }

    [Column("proveedor_id")]
    public int ProveedorId { get; set; }

    [Column("empleado_id")]
    public int EmpleadoId { get; set; }

    [Column("almacen_id")]
    public int AlmacenId { get; set; }

    [Column("fecha_compra", TypeName = "datetime")]
    public DateTime FechaCompra { get; set; }

    [Column("fecha_entrega_estimada")]
    public DateOnly? FechaEntregaEstimada { get; set; }

    [Column("subtotal", TypeName = "decimal(12, 2)")]
    public decimal Subtotal { get; set; }

    [Column("impuesto", TypeName = "decimal(12, 2)")]
    public decimal? Impuesto { get; set; }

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

    [ForeignKey("AlmacenId")]
    [InverseProperty("Compras")]
    public virtual Almacene Almacen { get; set; } = null!;

    [InverseProperty("Compra")]
    public virtual ICollection<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();

    [ForeignKey("EmpleadoId")]
    [InverseProperty("Compras")]
    public virtual Empleado Empleado { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("CompraIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("CompraIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("CompraIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("ProveedorId")]
    [InverseProperty("Compras")]
    public virtual Proveedore Proveedor { get; set; } = null!;

    [InverseProperty("Compra")]
    public virtual ICollection<RecepcionesCompra> RecepcionesCompras { get; set; } = new List<RecepcionesCompra>();
}
