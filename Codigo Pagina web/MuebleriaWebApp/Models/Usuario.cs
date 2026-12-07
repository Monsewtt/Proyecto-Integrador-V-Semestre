using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MuebleriaWebApp.Models;

[Index("EmpleadoId", Name = "UQ__Usuarios__6FBB65FC324338A8", IsUnique = true)]
[Index("NombreUsuario", Name = "UQ__Usuarios__D4D22D745027452E", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("usuario_id")]
    public int UsuarioId { get; set; }

    [Column("empleado_id")]
    public int EmpleadoId { get; set; }

    [Column("rol_id")]
    public int RolId { get; set; }

    [Column("nombre_usuario")]
    [StringLength(50)]
    public string NombreUsuario { get; set; } = null!;

    [Column("contrasena_hash")]
    [StringLength(255)]
    public string ContrasenaHash { get; set; } = null!;

    [Column("fecha_creacion", TypeName = "datetime")]
    public DateTime? FechaCreacion { get; set; }

    [Column("ultimo_acceso", TypeName = "datetime")]
    public DateTime? UltimoAcceso { get; set; }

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

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Acabado> AcabadoIdUserCreateNavigations { get; set; } = new List<Acabado>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Acabado> AcabadoIdUserDeleteNavigations { get; set; } = new List<Acabado>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Acabado> AcabadoIdUserUpdateNavigations { get; set; } = new List<Acabado>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Almacene> AlmaceneIdUserCreateNavigations { get; set; } = new List<Almacene>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Almacene> AlmaceneIdUserDeleteNavigations { get; set; } = new List<Almacene>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Almacene> AlmaceneIdUserUpdateNavigations { get; set; } = new List<Almacene>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<BitacoraAuditorium> BitacoraAuditoriumIdUserCreateNavigations { get; set; } = new List<BitacoraAuditorium>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<BitacoraAuditorium> BitacoraAuditoriumIdUserDeleteNavigations { get; set; } = new List<BitacoraAuditorium>();

    [InverseProperty("IdUserNavigation")]
    public virtual ICollection<BitacoraAuditorium> BitacoraAuditoriumIdUserNavigations { get; set; } = new List<BitacoraAuditorium>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<BitacoraAuditorium> BitacoraAuditoriumIdUserUpdateNavigations { get; set; } = new List<BitacoraAuditorium>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<CategoriasProducto> CategoriasProductoIdUserCreateNavigations { get; set; } = new List<CategoriasProducto>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<CategoriasProducto> CategoriasProductoIdUserDeleteNavigations { get; set; } = new List<CategoriasProducto>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<CategoriasProducto> CategoriasProductoIdUserUpdateNavigations { get; set; } = new List<CategoriasProducto>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Cliente> ClienteIdUserCreateNavigations { get; set; } = new List<Cliente>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Cliente> ClienteIdUserDeleteNavigations { get; set; } = new List<Cliente>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Cliente> ClienteIdUserUpdateNavigations { get; set; } = new List<Cliente>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Colore> ColoreIdUserCreateNavigations { get; set; } = new List<Colore>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Colore> ColoreIdUserDeleteNavigations { get; set; } = new List<Colore>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Colore> ColoreIdUserUpdateNavigations { get; set; } = new List<Colore>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Compra> CompraIdUserCreateNavigations { get; set; } = new List<Compra>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Compra> CompraIdUserDeleteNavigations { get; set; } = new List<Compra>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Compra> CompraIdUserUpdateNavigations { get; set; } = new List<Compra>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Contacto> ContactoIdUserCreateNavigations { get; set; } = new List<Contacto>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Contacto> ContactoIdUserDeleteNavigations { get; set; } = new List<Contacto>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Contacto> ContactoIdUserUpdateNavigations { get; set; } = new List<Contacto>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Cotizacione> CotizacioneIdUserCreateNavigations { get; set; } = new List<Cotizacione>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Cotizacione> CotizacioneIdUserDeleteNavigations { get; set; } = new List<Cotizacione>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Cotizacione> CotizacioneIdUserUpdateNavigations { get; set; } = new List<Cotizacione>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<CuentasPorCobrar> CuentasPorCobrarIdUserCreateNavigations { get; set; } = new List<CuentasPorCobrar>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<CuentasPorCobrar> CuentasPorCobrarIdUserDeleteNavigations { get; set; } = new List<CuentasPorCobrar>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<CuentasPorCobrar> CuentasPorCobrarIdUserUpdateNavigations { get; set; } = new List<CuentasPorCobrar>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Departamento> DepartamentoIdUserCreateNavigations { get; set; } = new List<Departamento>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Departamento> DepartamentoIdUserDeleteNavigations { get; set; } = new List<Departamento>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Departamento> DepartamentoIdUserUpdateNavigations { get; set; } = new List<Departamento>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Descuento> DescuentoIdUserCreateNavigations { get; set; } = new List<Descuento>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Descuento> DescuentoIdUserDeleteNavigations { get; set; } = new List<Descuento>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Descuento> DescuentoIdUserUpdateNavigations { get; set; } = new List<Descuento>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<DetalleCompra> DetalleCompraIdUserCreateNavigations { get; set; } = new List<DetalleCompra>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<DetalleCompra> DetalleCompraIdUserDeleteNavigations { get; set; } = new List<DetalleCompra>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<DetalleCompra> DetalleCompraIdUserUpdateNavigations { get; set; } = new List<DetalleCompra>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<DetalleCotizacion> DetalleCotizacionIdUserCreateNavigations { get; set; } = new List<DetalleCotizacion>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<DetalleCotizacion> DetalleCotizacionIdUserDeleteNavigations { get; set; } = new List<DetalleCotizacion>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<DetalleCotizacion> DetalleCotizacionIdUserUpdateNavigations { get; set; } = new List<DetalleCotizacion>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<DetalleDevolucion> DetalleDevolucionIdUserCreateNavigations { get; set; } = new List<DetalleDevolucion>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<DetalleDevolucion> DetalleDevolucionIdUserDeleteNavigations { get; set; } = new List<DetalleDevolucion>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<DetalleDevolucion> DetalleDevolucionIdUserUpdateNavigations { get; set; } = new List<DetalleDevolucion>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<DetalleEnvio> DetalleEnvioIdUserCreateNavigations { get; set; } = new List<DetalleEnvio>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<DetalleEnvio> DetalleEnvioIdUserDeleteNavigations { get; set; } = new List<DetalleEnvio>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<DetalleEnvio> DetalleEnvioIdUserUpdateNavigations { get; set; } = new List<DetalleEnvio>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<DetalleRecepcion> DetalleRecepcionIdUserCreateNavigations { get; set; } = new List<DetalleRecepcion>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<DetalleRecepcion> DetalleRecepcionIdUserDeleteNavigations { get; set; } = new List<DetalleRecepcion>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<DetalleRecepcion> DetalleRecepcionIdUserUpdateNavigations { get; set; } = new List<DetalleRecepcion>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<DetalleVentum> DetalleVentumIdUserCreateNavigations { get; set; } = new List<DetalleVentum>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<DetalleVentum> DetalleVentumIdUserDeleteNavigations { get; set; } = new List<DetalleVentum>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<DetalleVentum> DetalleVentumIdUserUpdateNavigations { get; set; } = new List<DetalleVentum>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Devolucione> DevolucioneIdUserCreateNavigations { get; set; } = new List<Devolucione>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Devolucione> DevolucioneIdUserDeleteNavigations { get; set; } = new List<Devolucione>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Devolucione> DevolucioneIdUserUpdateNavigations { get; set; } = new List<Devolucione>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Direccione> DireccioneIdUserCreateNavigations { get; set; } = new List<Direccione>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Direccione> DireccioneIdUserDeleteNavigations { get; set; } = new List<Direccione>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Direccione> DireccioneIdUserUpdateNavigations { get; set; } = new List<Direccione>();

    [ForeignKey("EmpleadoId")]
    [InverseProperty("Usuario")]
    public virtual Empleado Empleado { get; set; } = null!;

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Empleado> EmpleadoIdUserCreateNavigations { get; set; } = new List<Empleado>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Empleado> EmpleadoIdUserDeleteNavigations { get; set; } = new List<Empleado>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Empleado> EmpleadoIdUserUpdateNavigations { get; set; } = new List<Empleado>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Envio> EnvioIdUserCreateNavigations { get; set; } = new List<Envio>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Envio> EnvioIdUserDeleteNavigations { get; set; } = new List<Envio>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Envio> EnvioIdUserUpdateNavigations { get; set; } = new List<Envio>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Equipo> EquipoIdUserCreateNavigations { get; set; } = new List<Equipo>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Equipo> EquipoIdUserDeleteNavigations { get; set; } = new List<Equipo>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Equipo> EquipoIdUserUpdateNavigations { get; set; } = new List<Equipo>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Estilo> EstiloIdUserCreateNavigations { get; set; } = new List<Estilo>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Estilo> EstiloIdUserDeleteNavigations { get; set; } = new List<Estilo>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Estilo> EstiloIdUserUpdateNavigations { get; set; } = new List<Estilo>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Factura> FacturaIdUserCreateNavigations { get; set; } = new List<Factura>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Factura> FacturaIdUserDeleteNavigations { get; set; } = new List<Factura>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Factura> FacturaIdUserUpdateNavigations { get; set; } = new List<Factura>();

    [ForeignKey("IdUserCreate")]
    [InverseProperty("InverseIdUserCreateNavigation")]
    public virtual Usuario? IdUserCreateNavigation { get; set; }

    [ForeignKey("IdUserDelete")]
    [InverseProperty("InverseIdUserDeleteNavigation")]
    public virtual Usuario? IdUserDeleteNavigation { get; set; }

    [ForeignKey("IdUserUpdate")]
    [InverseProperty("InverseIdUserUpdateNavigation")]
    public virtual Usuario? IdUserUpdateNavigation { get; set; }

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<ImagenesProducto> ImagenesProductoIdUserCreateNavigations { get; set; } = new List<ImagenesProducto>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<ImagenesProducto> ImagenesProductoIdUserDeleteNavigations { get; set; } = new List<ImagenesProducto>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<ImagenesProducto> ImagenesProductoIdUserUpdateNavigations { get; set; } = new List<ImagenesProducto>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Impuesto> ImpuestoIdUserCreateNavigations { get; set; } = new List<Impuesto>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Impuesto> ImpuestoIdUserDeleteNavigations { get; set; } = new List<Impuesto>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Impuesto> ImpuestoIdUserUpdateNavigations { get; set; } = new List<Impuesto>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Inventario> InventarioIdUserCreateNavigations { get; set; } = new List<Inventario>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Inventario> InventarioIdUserDeleteNavigations { get; set; } = new List<Inventario>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Inventario> InventarioIdUserUpdateNavigations { get; set; } = new List<Inventario>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Usuario> InverseIdUserCreateNavigation { get; set; } = new List<Usuario>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Usuario> InverseIdUserDeleteNavigation { get; set; } = new List<Usuario>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Usuario> InverseIdUserUpdateNavigation { get; set; } = new List<Usuario>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Marca> MarcaIdUserCreateNavigations { get; set; } = new List<Marca>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Marca> MarcaIdUserDeleteNavigations { get; set; } = new List<Marca>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Marca> MarcaIdUserUpdateNavigations { get; set; } = new List<Marca>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Materiale> MaterialeIdUserCreateNavigations { get; set; } = new List<Materiale>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Materiale> MaterialeIdUserDeleteNavigations { get; set; } = new List<Materiale>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Materiale> MaterialeIdUserUpdateNavigations { get; set; } = new List<Materiale>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<MetodosPago> MetodosPagoIdUserCreateNavigations { get; set; } = new List<MetodosPago>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<MetodosPago> MetodosPagoIdUserDeleteNavigations { get; set; } = new List<MetodosPago>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<MetodosPago> MetodosPagoIdUserUpdateNavigations { get; set; } = new List<MetodosPago>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Modelo> ModeloIdUserCreateNavigations { get; set; } = new List<Modelo>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Modelo> ModeloIdUserDeleteNavigations { get; set; } = new List<Modelo>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Modelo> ModeloIdUserUpdateNavigations { get; set; } = new List<Modelo>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<MovimientosInventario> MovimientosInventarioIdUserCreateNavigations { get; set; } = new List<MovimientosInventario>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<MovimientosInventario> MovimientosInventarioIdUserDeleteNavigations { get; set; } = new List<MovimientosInventario>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<MovimientosInventario> MovimientosInventarioIdUserUpdateNavigations { get; set; } = new List<MovimientosInventario>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Pago> PagoIdUserCreateNavigations { get; set; } = new List<Pago>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Pago> PagoIdUserDeleteNavigations { get; set; } = new List<Pago>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Pago> PagoIdUserUpdateNavigations { get; set; } = new List<Pago>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Permiso> PermisoIdUserCreateNavigations { get; set; } = new List<Permiso>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Permiso> PermisoIdUserDeleteNavigations { get; set; } = new List<Permiso>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Permiso> PermisoIdUserUpdateNavigations { get; set; } = new List<Permiso>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Persona> PersonaIdUserCreateNavigations { get; set; } = new List<Persona>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Persona> PersonaIdUserDeleteNavigations { get; set; } = new List<Persona>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Persona> PersonaIdUserUpdateNavigations { get; set; } = new List<Persona>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<ProductoDescuento> ProductoDescuentoIdUserCreateNavigations { get; set; } = new List<ProductoDescuento>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<ProductoDescuento> ProductoDescuentoIdUserDeleteNavigations { get; set; } = new List<ProductoDescuento>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<ProductoDescuento> ProductoDescuentoIdUserUpdateNavigations { get; set; } = new List<ProductoDescuento>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Producto> ProductoIdUserCreateNavigations { get; set; } = new List<Producto>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Producto> ProductoIdUserDeleteNavigations { get; set; } = new List<Producto>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Producto> ProductoIdUserUpdateNavigations { get; set; } = new List<Producto>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<ProductoMaterial> ProductoMaterialIdUserCreateNavigations { get; set; } = new List<ProductoMaterial>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<ProductoMaterial> ProductoMaterialIdUserDeleteNavigations { get; set; } = new List<ProductoMaterial>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<ProductoMaterial> ProductoMaterialIdUserUpdateNavigations { get; set; } = new List<ProductoMaterial>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Proveedore> ProveedoreIdUserCreateNavigations { get; set; } = new List<Proveedore>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Proveedore> ProveedoreIdUserDeleteNavigations { get; set; } = new List<Proveedore>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Proveedore> ProveedoreIdUserUpdateNavigations { get; set; } = new List<Proveedore>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Puesto> PuestoIdUserCreateNavigations { get; set; } = new List<Puesto>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Puesto> PuestoIdUserDeleteNavigations { get; set; } = new List<Puesto>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Puesto> PuestoIdUserUpdateNavigations { get; set; } = new List<Puesto>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<RecepcionesCompra> RecepcionesCompraIdUserCreateNavigations { get; set; } = new List<RecepcionesCompra>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<RecepcionesCompra> RecepcionesCompraIdUserDeleteNavigations { get; set; } = new List<RecepcionesCompra>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<RecepcionesCompra> RecepcionesCompraIdUserUpdateNavigations { get; set; } = new List<RecepcionesCompra>();

    [ForeignKey("RolId")]
    [InverseProperty("Usuarios")]
    public virtual Role Rol { get; set; } = null!;

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<RolPermiso> RolPermisoIdUserCreateNavigations { get; set; } = new List<RolPermiso>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<RolPermiso> RolPermisoIdUserDeleteNavigations { get; set; } = new List<RolPermiso>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<RolPermiso> RolPermisoIdUserUpdateNavigations { get; set; } = new List<RolPermiso>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Role> RoleIdUserCreateNavigations { get; set; } = new List<Role>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Role> RoleIdUserDeleteNavigations { get; set; } = new List<Role>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Role> RoleIdUserUpdateNavigations { get; set; } = new List<Role>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<SubcategoriasProducto> SubcategoriasProductoIdUserCreateNavigations { get; set; } = new List<SubcategoriasProducto>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<SubcategoriasProducto> SubcategoriasProductoIdUserDeleteNavigations { get; set; } = new List<SubcategoriasProducto>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<SubcategoriasProducto> SubcategoriasProductoIdUserUpdateNavigations { get; set; } = new List<SubcategoriasProducto>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Sucursale> SucursaleIdUserCreateNavigations { get; set; } = new List<Sucursale>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Sucursale> SucursaleIdUserDeleteNavigations { get; set; } = new List<Sucursale>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Sucursale> SucursaleIdUserUpdateNavigations { get; set; } = new List<Sucursale>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<TiposMovimiento> TiposMovimientoIdUserCreateNavigations { get; set; } = new List<TiposMovimiento>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<TiposMovimiento> TiposMovimientoIdUserDeleteNavigations { get; set; } = new List<TiposMovimiento>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<TiposMovimiento> TiposMovimientoIdUserUpdateNavigations { get; set; } = new List<TiposMovimiento>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Transportista> TransportistaIdUserCreateNavigations { get; set; } = new List<Transportista>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Transportista> TransportistaIdUserDeleteNavigations { get; set; } = new List<Transportista>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Transportista> TransportistaIdUserUpdateNavigations { get; set; } = new List<Transportista>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<UbicacionesAlmacen> UbicacionesAlmacenIdUserCreateNavigations { get; set; } = new List<UbicacionesAlmacen>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<UbicacionesAlmacen> UbicacionesAlmacenIdUserDeleteNavigations { get; set; } = new List<UbicacionesAlmacen>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<UbicacionesAlmacen> UbicacionesAlmacenIdUserUpdateNavigations { get; set; } = new List<UbicacionesAlmacen>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<VariantesProducto> VariantesProductoIdUserCreateNavigations { get; set; } = new List<VariantesProducto>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<VariantesProducto> VariantesProductoIdUserDeleteNavigations { get; set; } = new List<VariantesProducto>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<VariantesProducto> VariantesProductoIdUserUpdateNavigations { get; set; } = new List<VariantesProducto>();

    [InverseProperty("IdUserCreateNavigation")]
    public virtual ICollection<Venta> VentaIdUserCreateNavigations { get; set; } = new List<Venta>();

    [InverseProperty("IdUserDeleteNavigation")]
    public virtual ICollection<Venta> VentaIdUserDeleteNavigations { get; set; } = new List<Venta>();

    [InverseProperty("IdUserUpdateNavigation")]
    public virtual ICollection<Venta> VentaIdUserUpdateNavigations { get; set; } = new List<Venta>();
}
