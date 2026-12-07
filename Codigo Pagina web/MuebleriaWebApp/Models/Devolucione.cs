using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Devolucione
{
    [Key]
    [Column("devolucion_id")]
    public int DevolucionId { get; set; }

    [Column("venta_id")]
    public int VentaId { get; set; }

    [Column("empleado_id")]
    public int EmpleadoId { get; set; }

    [Column("fecha_devolucion", TypeName = "datetime")]
    public DateTime FechaDevolucion { get; set; }

    [Column("motivo")]
    [StringLength(250)]
    public string Motivo { get; set; } = null!;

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

    [InverseProperty("Devolucion")]
    public virtual ICollection<DetalleDevolucion> DetalleDevolucions { get; set; } = new List<DetalleDevolucion>();

    [ForeignKey("EmpleadoId")]
    [InverseProperty("Devoluciones")]
    public virtual Empleado Empleado { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("DevolucioneIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("DevolucioneIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("DevolucioneIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("VentaId")]
    [InverseProperty("Devoluciones")]
    public virtual Venta Venta { get; set; } = null!;
}
