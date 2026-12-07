using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Contacto
{
    [Key]
    [Column("contacto_id")]
    public int ContactoId { get; set; }

    [Column("cliente_id")]
    public int? ClienteId { get; set; }

    [Column("proveedor_id")]
    public int? ProveedorId { get; set; }

    [Column("nombre_contacto")]
    [StringLength(100)]
    public string? NombreContacto { get; set; }

    [Column("telefono")]
    [StringLength(20)]
    public string? Telefono { get; set; }

    [Column("correo")]
    [StringLength(120)]
    public string? Correo { get; set; }

    [Column("cargo")]
    [StringLength(60)]
    public string? Cargo { get; set; }

    [Column("tipo_contacto")]
    [StringLength(30)]
    public string? TipoContacto { get; set; }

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
    [InverseProperty("Contactos")]
    public virtual Cliente? Cliente { get; set; }

    [ForeignKey("IdUserCreate")]
    [InverseProperty("ContactoIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("ContactoIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("ContactoIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("ProveedorId")]
    [InverseProperty("Contactos")]
    public virtual Proveedore? Proveedor { get; set; }
}
