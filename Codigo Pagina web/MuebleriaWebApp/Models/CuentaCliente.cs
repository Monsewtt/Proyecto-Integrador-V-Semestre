
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MuebleriaWebApp.Models
{
    [Table("Cuentas_Clientes")]
    public class CuentaCliente
    {
        [Key]
        [Column("cliente_id")]
        public int ClienteId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("contrasena_hash")]
        public string ContrasenaHash { get; set; } = null!;

        [Column("fecha_creacion")]
        public DateTimeOffset FechaCreacion { get; set; }

        [Column("ultimo_acceso")]
        public DateTimeOffset? UltimoAcceso { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("estado")]
        public string Estado { get; set; } = "Activo";

        [Column("isActive")]
        public bool IsActive { get; set; }

        [ForeignKey(nameof(ClienteId))]
        public virtual Cliente Cliente { get; set; } = null!;
    }
}
