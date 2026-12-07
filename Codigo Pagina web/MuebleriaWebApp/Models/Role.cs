using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Index("Nombre", Name = "UQ__Roles__72AFBCC688914AC2", IsUnique = true)]
public partial class Role
{
    [Key]
    [Column("rol_id")]
    public int RolId { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(150)]
    public string? Descripcion { get; set; }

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
    [InverseProperty("RoleIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("RoleIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("RoleIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("Rol")]
    public virtual ICollection<RolPermiso> RolPermisos { get; set; } = new List<RolPermiso>();

    [InverseProperty("Rol")]
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
