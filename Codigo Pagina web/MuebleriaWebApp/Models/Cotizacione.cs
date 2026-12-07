using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Cotizacione
{
    [Key]
    [Column("cotizacion_id")]
    public int CotizacionId { get; set; }

    [Column("cliente_id")]
    public int ClienteId { get; set; }

    [Column("empleado_id")]
    public int EmpleadoId { get; set; }

    [Column("fecha_cotizacion", TypeName = "datetime")]
    public DateTime FechaCotizacion { get; set; }

    [Column("fecha_vencimiento")]
    public DateOnly? FechaVencimiento { get; set; }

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

    [ForeignKey("ClienteId")]
    [InverseProperty("Cotizaciones")]
    public virtual Cliente Cliente { get; set; } = null!;

    [InverseProperty("Cotizacion")]
    public virtual ICollection<DetalleCotizacion> DetalleCotizacions { get; set; } = new List<DetalleCotizacion>();

    [ForeignKey("EmpleadoId")]
    [InverseProperty("Cotizaciones")]
    public virtual Empleado Empleado { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("CotizacioneIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("CotizacioneIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("CotizacioneIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }
}
