using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Envio
{
    [Key]
    [Column("envio_id")]
    public int EnvioId { get; set; }

    [Column("venta_id")]
    public int VentaId { get; set; }

    [Column("transportista_id")]
    public int TransportistaId { get; set; }

    [Column("direccion_id")]
    public int DireccionId { get; set; }

    [Column("fecha_salida", TypeName = "datetime")]
    public DateTime? FechaSalida { get; set; }

    [Column("fecha_entrega_estimada")]
    public DateOnly? FechaEntregaEstimada { get; set; }

    [Column("fecha_entrega_real", TypeName = "datetime")]
    public DateTime? FechaEntregaReal { get; set; }

    [Column("costo_envio", TypeName = "decimal(12, 2)")]
    public decimal? CostoEnvio { get; set; }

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

    [InverseProperty("Envio")]
    public virtual ICollection<DetalleEnvio> DetalleEnvios { get; set; } = new List<DetalleEnvio>();

    [ForeignKey("DireccionId")]
    [InverseProperty("Envios")]
    public virtual Direccione Direccion { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("EnvioIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("EnvioIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("EnvioIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("TransportistaId")]
    [InverseProperty("Envios")]
    public virtual Transportista Transportista { get; set; } = null!;

    [ForeignKey("VentaId")]
    [InverseProperty("Envios")]
    public virtual Venta Venta { get; set; } = null!;
}
