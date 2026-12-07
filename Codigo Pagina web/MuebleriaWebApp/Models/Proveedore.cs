using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Proveedore
{
    [Key]
    [Column("proveedor_id")]
    public int ProveedorId { get; set; }

    [Column("nombre")]
    [StringLength(120)]
    public string Nombre { get; set; } = null!;

    [Column("rfc")]
    [StringLength(13)]
    public string? Rfc { get; set; }

    [Column("telefono")]
    [StringLength(20)]
    public string? Telefono { get; set; }

    [Column("correo")]
    [StringLength(120)]
    public string? Correo { get; set; }

    [Column("sitio_web")]
    [StringLength(150)]
    public string? SitioWeb { get; set; }

    [Column("fecha_registro")]
    public DateOnly? FechaRegistro { get; set; }

    [Column("estado")]
    [StringLength(20)]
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

    [InverseProperty("Proveedor")]
    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();

    [InverseProperty("Proveedor")]
    public virtual ICollection<Contacto> Contactos { get; set; } = new List<Contacto>();

    [InverseProperty("Proveedor")]
    public virtual ICollection<Direccione> Direcciones { get; set; } = new List<Direccione>();

    [ForeignKey("IdUserCreate")]
    [InverseProperty("ProveedoreIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("ProveedoreIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("ProveedoreIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }
}
