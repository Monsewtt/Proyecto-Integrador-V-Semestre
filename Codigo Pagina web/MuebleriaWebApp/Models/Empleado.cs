using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

public partial class Empleado
{
    [Key]
    [Column("empleado_id")]
    public int EmpleadoId { get; set; }

    [Column("sucursal_id")]
    public int SucursalId { get; set; }

    [Column("departamento_id")]
    public int DepartamentoId { get; set; }

    [Column("puesto_id")]
    public int PuestoId { get; set; }

    [Column("fecha_contratacion")]
    public DateOnly FechaContratacion { get; set; }

    [Column("salario", TypeName = "decimal(12, 2)")]
    public decimal Salario { get; set; }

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

    [InverseProperty("Empleado")]
    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();

    [InverseProperty("Empleado")]
    public virtual ICollection<Cotizacione> Cotizaciones { get; set; } = new List<Cotizacione>();

    [ForeignKey("DepartamentoId")]
    [InverseProperty("Empleados")]
    public virtual Departamento Departamento { get; set; } = null!;

    [InverseProperty("Empleado")]
    public virtual ICollection<Devolucione> Devoluciones { get; set; } = new List<Devolucione>();

    [ForeignKey("EmpleadoId")]
    [InverseProperty("Empleado")]
    public virtual Persona EmpleadoNavigation { get; set; } = null!;

    [ForeignKey("IdUserCreate")]
    [InverseProperty("EmpleadoIdUserCreateNavigations")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("EmpleadoIdUserDeleteNavigations")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("EmpleadoIdUserUpdateNavigations")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("Empleado")]
    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    [ForeignKey("PuestoId")]
    [InverseProperty("Empleados")]
    public virtual Puesto Puesto { get; set; } = null!;

    [InverseProperty("Empleado")]
    public virtual ICollection<RecepcionesCompra> RecepcionesCompras { get; set; } = new List<RecepcionesCompra>();

    [ForeignKey("SucursalId")]
    [InverseProperty("Empleados")]
    public virtual Sucursale Sucursal { get; set; } = null!;

    [InverseProperty("Empleado")]
    public virtual Usuario? Usuario { get; set; }

    [InverseProperty("Empleado")]
    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
