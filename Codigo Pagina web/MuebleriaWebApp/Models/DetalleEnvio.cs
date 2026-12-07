using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Detalle_Envio")]
public partial class DetalleEnvio
{
    [Key]
    [Column("detalle_envio_id")]
    public int DetalleEnvioId { get; set; }

    [Column("envio_id")]
    public int EnvioId { get; set; }

    [Column("detalle_venta_id")]
    public int DetalleVentaId { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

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
    [InverseProperty("DetalleEnvios")]
    public virtual DetalleVentum DetalleVenta { get; set; } = null!;

    [ForeignKey("EnvioId")]
    [InverseProperty("DetalleEnvios")]
    public virtual Envio Envio { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("DetalleEnvioIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("DetalleEnvioIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("DetalleEnvioIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }
}
