using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Direccione
{
    [Key]
    [Column("direccion_id")]
    public int DireccionId { get; set; }

    [Column("cliente_id")]
    public int? ClienteId { get; set; }

    [Column("proveedor_id")]
    public int? ProveedorId { get; set; }

    [Column("calle")]
    [StringLength(100)]
    public string Calle { get; set; } = null!;

    [Column("numero_exterior")]
    [StringLength(20)]
    public string? NumeroExterior { get; set; }

    [Column("numero_interior")]
    [StringLength(20)]
    public string? NumeroInterior { get; set; }

    [Column("colonia")]
    [StringLength(100)]
    public string? Colonia { get; set; }

    [Column("ciudad")]
    [StringLength(80)]
    public string? Ciudad { get; set; }

    [Column("estado")]
    [StringLength(80)]
    public string? Estado { get; set; }

    [Column("codigo_postal")]
    [StringLength(10)]
    public string? CodigoPostal { get; set; }

    [Column("pais")]
    [StringLength(60)]
    public string? Pais { get; set; }

    [Column("referencia")]
    [StringLength(200)]
    public string? Referencia { get; set; }

    [Column("tipo_direccion")]
    [StringLength(30)]
    public string? TipoDireccion { get; set; }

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
    [InverseProperty("Direcciones")]
    public virtual Cliente? Cliente { get; set; }

    [InverseProperty("Direccion")]
    public virtual ICollection<Envio> Envios { get; set; } = new List<Envio>();

    [ForeignKey("IdUserCreate")]
    [InverseProperty("DireccioneIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("DireccioneIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("DireccioneIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [ForeignKey("ProveedorId")]
    [InverseProperty("Direcciones")]
    public virtual Proveedore? Proveedor { get; set; }
}
