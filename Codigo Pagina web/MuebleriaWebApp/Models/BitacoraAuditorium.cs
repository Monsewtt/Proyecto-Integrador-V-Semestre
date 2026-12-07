using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Table("Bitacora_Auditoria")]
public partial class BitacoraAuditorium
{
    [Key]
    [Column("idAudit")]
    public int IdAudit { get; set; }

    [Column("idUser")]
    public int IdUser { get; set; }

    [Column("idComputer")]
    public int? IdComputer { get; set; }

    [Column("tableName")]
    [StringLength(100)]
    public string TableName { get; set; } = null!;

    [Column("recordId")]
    public int RecordId { get; set; }

    [Column("actionType")]
    [StringLength(20)]
    public string ActionType { get; set; } = null!;

    [Column("dateAction")]
    [Precision(0)]
    public DateTimeOffset DateAction { get; set; }

    [Column("oldValues")]
    public string? OldValues { get; set; }

    [Column("newValues")]
    public string? NewValues { get; set; }

    [Column("ipAddress")]
    [StringLength(45)]
    [Unicode(false)]
    public string? IpAddress { get; set; }

    [Column("sessionId")]
    [StringLength(150)]
    public string? SessionId { get; set; }

    [Column("applicationName")]
    [StringLength(100)]
    public string? ApplicationName { get; set; }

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

    [ForeignKey("IdComputer")]
    [InverseProperty("BitacoraAuditoria")]
    public virtual Equipo? IdComputerNavigation { get; set; }

    [ForeignKey("IdUserCreate")]
    [InverseProperty("BitacoraAuditoriumIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("BitacoraAuditoriumIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUser")]
    [InverseProperty("BitacoraAuditoriumIdUserNavigations")]
    public virtual Usuario IdUserNavigation { get; set; } = null!;

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("BitacoraAuditoriumIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }
}
