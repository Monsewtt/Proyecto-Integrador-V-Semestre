using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MuebleriaWebApp.Data;

public partial class TiendaMueblesContext : DbContext
{
    public TiendaMueblesContext()
    {
    }

    public TiendaMueblesContext(DbContextOptions<TiendaMueblesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Acabado> Acabados { get; set; }

    public virtual DbSet<Almacene> Almacenes { get; set; }

    public virtual DbSet<BitacoraAuditorium> BitacoraAuditoria { get; set; }

    public virtual DbSet<CategoriasProducto> CategoriasProductos { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<CuentaCliente> CuentasClientes { get; set; }

    public virtual DbSet<Colore> Colores { get; set; }

    public virtual DbSet<Compra> Compras { get; set; }

    public virtual DbSet<Contacto> Contactos { get; set; }

    public virtual DbSet<Cotizacione> Cotizaciones { get; set; }

    public virtual DbSet<CuentasPorCobrar> CuentasPorCobrars { get; set; }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<Descuento> Descuentos { get; set; }

    public virtual DbSet<DetalleCompra> DetalleCompras { get; set; }

    public virtual DbSet<DetalleCotizacion> DetalleCotizacions { get; set; }

    public virtual DbSet<DetalleDevolucion> DetalleDevolucions { get; set; }

    public virtual DbSet<DetalleEnvio> DetalleEnvios { get; set; }

    public virtual DbSet<DetalleRecepcion> DetalleRecepcions { get; set; }

    public virtual DbSet<DetalleVentum> DetalleVenta { get; set; }

    public virtual DbSet<Devolucione> Devoluciones { get; set; }

    public virtual DbSet<Direccione> Direcciones { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Envio> Envios { get; set; }

    public virtual DbSet<Equipo> Equipos { get; set; }

    public virtual DbSet<Estilo> Estilos { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<ImagenesProducto> ImagenesProductos { get; set; }

    public virtual DbSet<Impuesto> Impuestos { get; set; }

    public virtual DbSet<Inventario> Inventarios { get; set; }

    public virtual DbSet<Marca> Marcas { get; set; }

    public virtual DbSet<Materiale> Materiales { get; set; }

    public virtual DbSet<MetodosPago> MetodosPagos { get; set; }

    public virtual DbSet<Modelo> Modelos { get; set; }

    public virtual DbSet<MovimientosInventario> MovimientosInventarios { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<ProductoDescuento> ProductoDescuentos { get; set; }

    public virtual DbSet<ProductoMaterial> ProductoMaterials { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<Puesto> Puestos { get; set; }

    public virtual DbSet<RecepcionesCompra> RecepcionesCompras { get; set; }

    public virtual DbSet<RolPermiso> RolPermisos { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SubcategoriasProducto> SubcategoriasProductos { get; set; }

    public virtual DbSet<Sucursale> Sucursales { get; set; }

    public virtual DbSet<TiposMovimiento> TiposMovimientos { get; set; }

    public virtual DbSet<Transportista> Transportistas { get; set; }

    public virtual DbSet<UbicacionesAlmacen> UbicacionesAlmacens { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VariantesProducto> VariantesProductos { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)

    {
        modelBuilder.HasDefaultSchema("dbo");
        modelBuilder.Entity<Acabado>(entity =>
        {
            entity.HasKey(e => e.AcabadoId).HasName("PK__Acabados__E8CA5E7063B8B869");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.AcabadoIdUserCreateNavigations).HasConstraintName("FK__Acabados__idUser__0D0FEE32");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.AcabadoIdUserDeleteNavigations).HasConstraintName("FK__Acabados__idUser__0EF836A4");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.AcabadoIdUserUpdateNavigations).HasConstraintName("FK__Acabados__idUser__0E04126B");
        });

        modelBuilder.Entity<Almacene>(entity =>
        {
            entity.HasKey(e => e.AlmacenId).HasName("PK__Almacene__44DBE5977B34ABC1");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.AlmaceneIdUserCreateNavigations).HasConstraintName("FK__Almacenes__idUse__15A53433");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.AlmaceneIdUserDeleteNavigations).HasConstraintName("FK__Almacenes__idUse__178D7CA5");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.AlmaceneIdUserUpdateNavigations).HasConstraintName("FK__Almacenes__idUse__1699586C");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Almacenes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Almacenes__sucur__2610A626");
        });

        modelBuilder.Entity<BitacoraAuditorium>(entity =>
        {
            entity.HasKey(e => e.IdAudit).HasName("PK__Bitacora__A0E9FA0875718426");

            entity.Property(e => e.DateAction).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdComputerNavigation).WithMany(p => p.BitacoraAuditoria).HasConstraintName("FK__Bitacora___idCom__63D8CE75");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.BitacoraAuditoriumIdUserNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Bitacora___idUse__62E4AA3C");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.BitacoraAuditoriumIdUserCreateNavigations).HasConstraintName("FK__Bitacora___idUse__60083D91");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.BitacoraAuditoriumIdUserDeleteNavigations).HasConstraintName("FK__Bitacora___idUse__61F08603");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.BitacoraAuditoriumIdUserUpdateNavigations).HasConstraintName("FK__Bitacora___idUse__60FC61CA");
        });

        modelBuilder.Entity<CategoriasProducto>(entity =>
        {
            entity.HasKey(e => e.CategoriaId).HasName("PK__Categori__DB875A4F4233C243");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.CategoriasProductoIdUserCreateNavigations).HasConstraintName("FK__Categoria__idUse__762C88DA");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.CategoriasProductoIdUserDeleteNavigations).HasConstraintName("FK__Categoria__idUse__7814D14C");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.CategoriasProductoIdUserUpdateNavigations).HasConstraintName("FK__Categoria__idUse__7720AD13");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.ClienteId).HasName("PK__Clientes__47E34D6462C6C764");

            entity.Property(e => e.ClienteId).ValueGeneratedNever();
            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ClienteNavigation).WithOne(p => p.Cliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Clientes__client__0D44F85C");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ClienteIdUserCreateNavigations).HasConstraintName("FK__Clientes__idUser__59904A2C");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ClienteIdUserDeleteNavigations).HasConstraintName("FK__Clientes__idUser__5B78929E");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ClienteIdUserUpdateNavigations).HasConstraintName("FK__Clientes__idUser__5A846E65");
        });

        // NUEVA CONFIGURACIÓN: CUENTAS DE CLIENTES
        modelBuilder.Entity<CuentaCliente>(entity =>
        {
            entity.HasKey(e => e.ClienteId);

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysdatetimeoffset())");

            entity.Property(e => e.Estado)
                .HasDefaultValue("Activo");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.HasOne(e => e.Cliente)
                .WithOne()
                .HasForeignKey<CuentaCliente>(e => e.ClienteId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Colore>(entity =>
        {
            entity.HasKey(e => e.ColorId).HasName("PK__Colores__1143CECB933301E2");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ColoreIdUserCreateNavigations).HasConstraintName("FK__Colores__idUserC__0A338187");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ColoreIdUserDeleteNavigations).HasConstraintName("FK__Colores__idUserD__0C1BC9F9");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ColoreIdUserUpdateNavigations).HasConstraintName("FK__Colores__idUserU__0B27A5C0");
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.CompraId).HasName("PK__Compras__7B94793C2AF9A218");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Almacen).WithMany(p => p.Compras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Compras__almacen__2F9A1060");

            entity.HasOne(d => d.Empleado).WithMany(p => p.Compras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Compras__emplead__2EA5EC27");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.CompraIdUserCreateNavigations).HasConstraintName("FK__Compras__idUserC__23F3538A");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.CompraIdUserDeleteNavigations).HasConstraintName("FK__Compras__idUserD__25DB9BFC");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.CompraIdUserUpdateNavigations).HasConstraintName("FK__Compras__idUserU__24E777C3");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.Compras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Compras__proveed__2DB1C7EE");
        });

        modelBuilder.Entity<Contacto>(entity =>
        {
            entity.HasKey(e => e.ContactoId).HasName("PK__Contacto__4B26960FEB1E879A");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Cliente).WithMany(p => p.Contactos).HasConstraintName("FK__Contactos__clien__17C286CF");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ContactoIdUserCreateNavigations).HasConstraintName("FK__Contactos__idUse__6D9742D9");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ContactoIdUserDeleteNavigations).HasConstraintName("FK__Contactos__idUse__6F7F8B4B");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ContactoIdUserUpdateNavigations).HasConstraintName("FK__Contactos__idUse__6E8B6712");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.Contactos).HasConstraintName("FK__Contactos__prove__18B6AB08");
        });

        modelBuilder.Entity<Cotizacione>(entity =>
        {
            entity.HasKey(e => e.CotizacionId).HasName("PK__Cotizaci__A52A08203DD595E7");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Cliente).WithMany(p => p.Cotizaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cotizacio__clien__3BFFE745");

            entity.HasOne(d => d.Empleado).WithMany(p => p.Cotizaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cotizacio__emple__3CF40B7E");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.CotizacioneIdUserCreateNavigations).HasConstraintName("FK__Cotizacio__idUse__351DDF8C");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.CotizacioneIdUserDeleteNavigations).HasConstraintName("FK__Cotizacio__idUse__370627FE");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.CotizacioneIdUserUpdateNavigations).HasConstraintName("FK__Cotizacio__idUse__361203C5");
        });

        modelBuilder.Entity<CuentasPorCobrar>(entity =>
        {
            entity.HasKey(e => e.CuentaId).HasName("PK__Cuentas___612B0861C07A2A76");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.CuentasPorCobrarIdUserCreateNavigations).HasConstraintName("FK__Cuentas_P__idUse__4C0144E4");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.CuentasPorCobrarIdUserDeleteNavigations).HasConstraintName("FK__Cuentas_P__idUse__4DE98D56");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.CuentasPorCobrarIdUserUpdateNavigations).HasConstraintName("FK__Cuentas_P__idUse__4CF5691D");

            entity.HasOne(d => d.Venta).WithOne(p => p.CuentasPorCobrar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cuentas_P__venta__44952D46");
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.DepartamentoId).HasName("PK__Departam__75D30A9CD102187F");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DepartamentoIdUserCreateNavigations).HasConstraintName("FK__Departame__idUse__50FB042B");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DepartamentoIdUserDeleteNavigations).HasConstraintName("FK__Departame__idUse__52E34C9D");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DepartamentoIdUserUpdateNavigations).HasConstraintName("FK__Departame__idUse__51EF2864");
        });

        modelBuilder.Entity<Descuento>(entity =>
        {
            entity.HasKey(e => e.DescuentoId).HasName("PK__Descuent__21FF5D065CAA24EA");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DescuentoIdUserCreateNavigations).HasConstraintName("FK__Descuento__idUse__3AD6B8E2");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DescuentoIdUserDeleteNavigations).HasConstraintName("FK__Descuento__idUse__3CBF0154");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DescuentoIdUserUpdateNavigations).HasConstraintName("FK__Descuento__idUse__3BCADD1B");
        });

        modelBuilder.Entity<DetalleCompra>(entity =>
        {
            entity.HasKey(e => e.DetalleCompraId).HasName("PK__Detalle___1395C720E12B8A18");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Compra).WithMany(p => p.DetalleCompras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_C__compr__308E3499");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DetalleCompraIdUserCreateNavigations).HasConstraintName("FK__Detalle_C__idUse__26CFC035");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DetalleCompraIdUserDeleteNavigations).HasConstraintName("FK__Detalle_C__idUse__28B808A7");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DetalleCompraIdUserUpdateNavigations).HasConstraintName("FK__Detalle_C__idUse__27C3E46E");

            entity.HasOne(d => d.Variante).WithMany(p => p.DetalleCompras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_C__varia__318258D2");
        });

        modelBuilder.Entity<DetalleCotizacion>(entity =>
        {
            entity.HasKey(e => e.DetalleCotizacionId).HasName("PK__Detalle___AFB61520F404C2CC");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.DetalleCotizacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_C__cotiz__3DE82FB7");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DetalleCotizacionIdUserCreateNavigations).HasConstraintName("FK__Detalle_C__idUse__37FA4C37");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DetalleCotizacionIdUserDeleteNavigations).HasConstraintName("FK__Detalle_C__idUse__39E294A9");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DetalleCotizacionIdUserUpdateNavigations).HasConstraintName("FK__Detalle_C__idUse__38EE7070");

            entity.HasOne(d => d.Variante).WithMany(p => p.DetalleCotizacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_C__varia__3EDC53F0");
        });

        modelBuilder.Entity<DetalleDevolucion>(entity =>
        {
            entity.HasKey(e => e.DetalleDevolucionId).HasName("PK__Detalle___4F4B09E3719EEEC5");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.DetalleVenta).WithMany(p => p.DetalleDevolucions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_D__detal__4D2A7347");

            entity.HasOne(d => d.Devolucion).WithMany(p => p.DetalleDevolucions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_D__devol__4C364F0E");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DetalleDevolucionIdUserCreateNavigations).HasConstraintName("FK__Detalle_D__idUse__5A4F643B");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DetalleDevolucionIdUserDeleteNavigations).HasConstraintName("FK__Detalle_D__idUse__5C37ACAD");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DetalleDevolucionIdUserUpdateNavigations).HasConstraintName("FK__Detalle_D__idUse__5B438874");
        });

        modelBuilder.Entity<DetalleEnvio>(entity =>
        {
            entity.HasKey(e => e.DetalleEnvioId).HasName("PK__Detalle___8D108D63E87C5B0E");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.DetalleVenta).WithMany(p => p.DetalleEnvios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_E__detal__4959E263");

            entity.HasOne(d => d.Envio).WithMany(p => p.DetalleEnvios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_E__envio__4865BE2A");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DetalleEnvioIdUserCreateNavigations).HasConstraintName("FK__Detalle_E__idUse__54968AE5");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DetalleEnvioIdUserDeleteNavigations).HasConstraintName("FK__Detalle_E__idUse__567ED357");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DetalleEnvioIdUserUpdateNavigations).HasConstraintName("FK__Detalle_E__idUse__558AAF1E");
        });

        modelBuilder.Entity<DetalleRecepcion>(entity =>
        {
            entity.HasKey(e => e.DetalleRecepcionId).HasName("PK__Detalle___C5A5A2ED21CB8653");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.DetalleCompra).WithMany(p => p.DetalleRecepcions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_R__detal__3552E9B6");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DetalleRecepcionIdUserCreateNavigations).HasConstraintName("FK__Detalle_R__idUse__2C88998B");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DetalleRecepcionIdUserDeleteNavigations).HasConstraintName("FK__Detalle_R__idUse__2E70E1FD");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DetalleRecepcionIdUserUpdateNavigations).HasConstraintName("FK__Detalle_R__idUse__2D7CBDC4");

            entity.HasOne(d => d.Recepcion).WithMany(p => p.DetalleRecepcions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_R__recep__345EC57D");
        });

        modelBuilder.Entity<DetalleVentum>(entity =>
        {
            entity.HasKey(e => e.DetalleVentaId).HasName("PK__Detalle___652699E3B1D4DBC0");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DetalleVentumIdUserCreateNavigations).HasConstraintName("FK__Detalle_V__idUse__324172E1");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DetalleVentumIdUserDeleteNavigations).HasConstraintName("FK__Detalle_V__idUse__3429BB53");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DetalleVentumIdUserUpdateNavigations).HasConstraintName("FK__Detalle_V__idUse__3335971A");

            entity.HasOne(d => d.Impuesto).WithMany(p => p.DetalleVenta).HasConstraintName("FK__Detalle_V__impue__3B0BC30C");

            entity.HasOne(d => d.Variante).WithMany(p => p.DetalleVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_V__varia__3A179ED3");

            entity.HasOne(d => d.Venta).WithMany(p => p.DetalleVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_V__venta__39237A9A");
        });

        modelBuilder.Entity<Devolucione>(entity =>
        {
            entity.HasKey(e => e.DevolucionId).HasName("PK__Devoluci__8E0C08B62BE831EC");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Empleado).WithMany(p => p.Devoluciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Devolucio__emple__4B422AD5");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DevolucioneIdUserCreateNavigations).HasConstraintName("FK__Devolucio__idUse__5772F790");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DevolucioneIdUserDeleteNavigations).HasConstraintName("FK__Devolucio__idUse__595B4002");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DevolucioneIdUserUpdateNavigations).HasConstraintName("FK__Devolucio__idUse__58671BC9");

            entity.HasOne(d => d.Venta).WithMany(p => p.Devoluciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Devolucio__venta__4A4E069C");
        });

        modelBuilder.Entity<Direccione>(entity =>
        {
            entity.HasKey(e => e.DireccionId).HasName("PK__Direccio__3CE1758C52B9D2AF");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Cliente).WithMany(p => p.Direcciones).HasConstraintName("FK__Direccion__clien__15DA3E5D");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.DireccioneIdUserCreateNavigations).HasConstraintName("FK__Direccion__idUse__6ABAD62E");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.DireccioneIdUserDeleteNavigations).HasConstraintName("FK__Direccion__idUse__6CA31EA0");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.DireccioneIdUserUpdateNavigations).HasConstraintName("FK__Direccion__idUse__6BAEFA67");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.Direcciones).HasConstraintName("FK__Direccion__prove__16CE6296");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.EmpleadoId).HasName("PK__Empleado__6FBB65FDA1EA6EE0");

            entity.Property(e => e.EmpleadoId).ValueGeneratedNever();
            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Departamento).WithMany(p => p.Empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Empleados__depar__10216507");

            entity.HasOne(d => d.EmpleadoNavigation).WithOne(p => p.Empleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Empleados__emple__0E391C95");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.EmpleadoIdUserCreateNavigations).HasConstraintName("FK__Empleados__idUse__5C6CB6D7");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.EmpleadoIdUserDeleteNavigations).HasConstraintName("FK__Empleados__idUse__5E54FF49");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.EmpleadoIdUserUpdateNavigations).HasConstraintName("FK__Empleados__idUse__5D60DB10");

            entity.HasOne(d => d.Puesto).WithMany(p => p.Empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Empleados__puest__11158940");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Empleados__sucur__0F2D40CE");
        });

        modelBuilder.Entity<Envio>(entity =>
        {
            entity.HasKey(e => e.EnvioId).HasName("PK__Envios__C67B9A034E718D70");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Direccion).WithMany(p => p.Envios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Envios__direccio__477199F1");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.EnvioIdUserCreateNavigations).HasConstraintName("FK__Envios__idUserCr__51BA1E3A");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.EnvioIdUserDeleteNavigations).HasConstraintName("FK__Envios__idUserDe__53A266AC");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.EnvioIdUserUpdateNavigations).HasConstraintName("FK__Envios__idUserUp__52AE4273");

            entity.HasOne(d => d.Transportista).WithMany(p => p.Envios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Envios__transpor__467D75B8");

            entity.HasOne(d => d.Venta).WithMany(p => p.Envios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Envios__venta_id__4589517F");
        });

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.HasKey(e => e.IdComputer).HasName("PK__Equipos__CB37860BA50FAC92");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.EquipoIdUserCreateNavigations).HasConstraintName("FK__Equipos__idUserC__5D2BD0E6");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.EquipoIdUserDeleteNavigations).HasConstraintName("FK__Equipos__idUserD__5F141958");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.EquipoIdUserUpdateNavigations).HasConstraintName("FK__Equipos__idUserU__5E1FF51F");
        });

        modelBuilder.Entity<Estilo>(entity =>
        {
            entity.HasKey(e => e.EstiloId).HasName("PK__Estilos__517EDC9A6F558838");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.EstiloIdUserCreateNavigations).HasConstraintName("FK__Estilos__idUserC__0FEC5ADD");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.EstiloIdUserDeleteNavigations).HasConstraintName("FK__Estilos__idUserD__11D4A34F");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.EstiloIdUserUpdateNavigations).HasConstraintName("FK__Estilos__idUserU__10E07F16");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.FacturaId).HasName("PK__Facturas__D4782DA01191C1FD");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.FacturaIdUserCreateNavigations).HasConstraintName("FK__Facturas__idUser__4924D839");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.FacturaIdUserDeleteNavigations).HasConstraintName("FK__Facturas__idUser__4B0D20AB");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.FacturaIdUserUpdateNavigations).HasConstraintName("FK__Facturas__idUser__4A18FC72");

            entity.HasOne(d => d.Venta).WithOne(p => p.Factura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Facturas__venta___43A1090D");
        });

        modelBuilder.Entity<ImagenesProducto>(entity =>
        {
            entity.HasKey(e => e.ImagenId).HasName("PK__Imagenes__F2174DD37D895A5F");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ImagenesProductoIdUserCreateNavigations).HasConstraintName("FK__Imagenes___idUse__12C8C788");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ImagenesProductoIdUserDeleteNavigations).HasConstraintName("FK__Imagenes___idUse__14B10FFA");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ImagenesProductoIdUserUpdateNavigations).HasConstraintName("FK__Imagenes___idUse__13BCEBC1");

            entity.HasOne(d => d.Producto).WithMany(p => p.ImagenesProductos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Imagenes___produ__251C81ED");
        });

        modelBuilder.Entity<Impuesto>(entity =>
        {
            entity.HasKey(e => e.ImpuestoId).HasName("PK__Impuesto__512895A12BE347F5");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ImpuestoIdUserCreateNavigations).HasConstraintName("FK__Impuestos__idUse__46486B8E");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ImpuestoIdUserDeleteNavigations).HasConstraintName("FK__Impuestos__idUse__4830B400");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ImpuestoIdUserUpdateNavigations).HasConstraintName("FK__Impuestos__idUse__473C8FC7");
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.HasKey(e => e.InventarioId).HasName("PK__Inventar__0CC7A13902242569");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Almacen).WithMany(p => p.Inventarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventari__almac__27F8EE98");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.InventarioIdUserCreateNavigations).HasConstraintName("FK__Inventari__idUse__1B5E0D89");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.InventarioIdUserDeleteNavigations).HasConstraintName("FK__Inventari__idUse__1D4655FB");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.InventarioIdUserUpdateNavigations).HasConstraintName("FK__Inventari__idUse__1C5231C2");

            entity.HasOne(d => d.Ubicacion).WithMany(p => p.Inventarios).HasConstraintName("FK__Inventari__ubica__28ED12D1");

            entity.HasOne(d => d.Variante).WithMany(p => p.Inventarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventari__varia__29E1370A");
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasKey(e => e.MarcaId).HasName("PK__Marcas__BBC43191BCA440C4");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.MarcaIdUserCreateNavigations).HasConstraintName("FK__Marcas__idUserCr__73501C2F");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.MarcaIdUserDeleteNavigations).HasConstraintName("FK__Marcas__idUserDe__753864A1");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.MarcaIdUserUpdateNavigations).HasConstraintName("FK__Marcas__idUserUp__74444068");
        });

        modelBuilder.Entity<Materiale>(entity =>
        {
            entity.HasKey(e => e.MaterialId).HasName("PK__Material__6BFE1D288E55CF15");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.MaterialeIdUserCreateNavigations).HasConstraintName("FK__Materiale__idUse__047AA831");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.MaterialeIdUserDeleteNavigations).HasConstraintName("FK__Materiale__idUse__0662F0A3");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.MaterialeIdUserUpdateNavigations).HasConstraintName("FK__Materiale__idUse__056ECC6A");
        });

        modelBuilder.Entity<MetodosPago>(entity =>
        {
            entity.HasKey(e => e.MetodoPagoId).HasName("PK__Metodos___DBF39997BF84737D");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.MetodosPagoIdUserCreateNavigations).HasConstraintName("FK__Metodos_P__idUse__408F9238");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.MetodosPagoIdUserDeleteNavigations).HasConstraintName("FK__Metodos_P__idUse__4277DAAA");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.MetodosPagoIdUserUpdateNavigations).HasConstraintName("FK__Metodos_P__idUse__4183B671");
        });

        modelBuilder.Entity<Modelo>(entity =>
        {
            entity.HasKey(e => e.ModeloId).HasName("PK__Modelos__DBED97616AE03DA1");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ModeloIdUserCreateNavigations).HasConstraintName("FK__Modelos__idUserC__7BE56230");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ModeloIdUserDeleteNavigations).HasConstraintName("FK__Modelos__idUserD__7DCDAAA2");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ModeloIdUserUpdateNavigations).HasConstraintName("FK__Modelos__idUserU__7CD98669");

            entity.HasOne(d => d.Marca).WithMany(p => p.Modelos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Modelos__marca_i__19AACF41");
        });

        modelBuilder.Entity<MovimientosInventario>(entity =>
        {
            entity.HasKey(e => e.MovimientoId).HasName("PK__Movimien__A87EF0E5E8CF87FA");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Empleado).WithMany(p => p.MovimientosInventarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__emple__2CBDA3B5");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.MovimientosInventarioIdUserCreateNavigations).HasConstraintName("FK__Movimient__idUse__2116E6DF");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.MovimientosInventarioIdUserDeleteNavigations).HasConstraintName("FK__Movimient__idUse__22FF2F51");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.MovimientosInventarioIdUserUpdateNavigations).HasConstraintName("FK__Movimient__idUse__220B0B18");

            entity.HasOne(d => d.Inventario).WithMany(p => p.MovimientosInventarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__inven__2AD55B43");

            entity.HasOne(d => d.TipoMovimiento).WithMany(p => p.MovimientosInventarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__tipo___2BC97F7C");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.PagoId).HasName("PK__Pagos__FFF0A58E1145E543");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.PagoIdUserCreateNavigations).HasConstraintName("FK__Pagos__idUserCre__436BFEE3");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.PagoIdUserDeleteNavigations).HasConstraintName("FK__Pagos__idUserDel__45544755");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.PagoIdUserUpdateNavigations).HasConstraintName("FK__Pagos__idUserUpd__4460231C");

            entity.HasOne(d => d.MetodoPago).WithMany(p => p.Pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pagos__metodo_pa__42ACE4D4");

            entity.HasOne(d => d.Venta).WithMany(p => p.Pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pagos__venta_id__41B8C09B");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.PermisoId).HasName("PK__Permisos__60B569CD2FBD9DA3");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.PermisoIdUserCreateNavigations).HasConstraintName("FK__Permisos__idUser__6501FCD8");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.PermisoIdUserDeleteNavigations).HasConstraintName("FK__Permisos__idUser__66EA454A");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.PermisoIdUserUpdateNavigations).HasConstraintName("FK__Permisos__idUser__65F62111");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.PersonaId).HasName("PK__Personas__189F813A3D7D7CAB");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.PersonaIdUserCreateNavigations).HasConstraintName("FK__Personas__idUser__56B3DD81");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.PersonaIdUserDeleteNavigations).HasConstraintName("FK__Personas__idUser__589C25F3");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.PersonaIdUserUpdateNavigations).HasConstraintName("FK__Personas__idUser__57A801BA");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.ProductoId).HasName("PK__Producto__FB5CEEEC26F72581");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Categoria).WithMany(p => p.Productos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productos__categ__1B9317B3");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ProductoIdUserCreateNavigations).HasConstraintName("FK__Productos__idUse__7EC1CEDB");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ProductoIdUserDeleteNavigations).HasConstraintName("FK__Productos__idUse__00AA174D");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ProductoIdUserUpdateNavigations).HasConstraintName("FK__Productos__idUse__7FB5F314");

            entity.HasOne(d => d.Marca).WithMany(p => p.Productos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productos__marca__1D7B6025");

            entity.HasOne(d => d.Modelo).WithMany(p => p.Productos).HasConstraintName("FK__Productos__model__1E6F845E");

            entity.HasOne(d => d.Subcategoria).WithMany(p => p.Productos).HasConstraintName("FK__Productos__subca__1C873BEC");
        });

        modelBuilder.Entity<ProductoDescuento>(entity =>
        {
            entity.HasKey(e => new { e.ProductoId, e.DescuentoId }).HasName("PK__Producto__89431B3C6BA2A078");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Descuento).WithMany(p => p.ProductoDescuentos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Producto___descu__40C49C62");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ProductoDescuentoIdUserCreateNavigations).HasConstraintName("FK__Producto___idUse__3DB3258D");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ProductoDescuentoIdUserDeleteNavigations).HasConstraintName("FK__Producto___idUse__3F9B6DFF");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ProductoDescuentoIdUserUpdateNavigations).HasConstraintName("FK__Producto___idUse__3EA749C6");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoDescuentos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Producto___produ__3FD07829");
        });

        modelBuilder.Entity<ProductoMaterial>(entity =>
        {
            entity.HasKey(e => new { e.ProductoId, e.MaterialId }).HasName("PK__Producto__6DE30F3EC6BFA4DC");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ProductoMaterialIdUserCreateNavigations).HasConstraintName("FK__Producto___idUse__075714DC");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ProductoMaterialIdUserDeleteNavigations).HasConstraintName("FK__Producto___idUse__093F5D4E");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ProductoMaterialIdUserUpdateNavigations).HasConstraintName("FK__Producto___idUse__084B3915");

            entity.HasOne(d => d.Material).WithMany(p => p.ProductoMaterials)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Producto___mater__24285DB4");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoMaterials)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Producto___produ__2334397B");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.ProveedorId).HasName("PK__Proveedo__88BBADA448F112DB");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.ProveedoreIdUserCreateNavigations).HasConstraintName("FK__Proveedor__idUse__7073AF84");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.ProveedoreIdUserDeleteNavigations).HasConstraintName("FK__Proveedor__idUse__725BF7F6");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.ProveedoreIdUserUpdateNavigations).HasConstraintName("FK__Proveedor__idUse__7167D3BD");
        });

        modelBuilder.Entity<Puesto>(entity =>
        {
            entity.HasKey(e => e.PuestoId).HasName("PK__Puestos__E52713E3316A8496");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.PuestoIdUserCreateNavigations).HasConstraintName("FK__Puestos__idUserC__53D770D6");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.PuestoIdUserDeleteNavigations).HasConstraintName("FK__Puestos__idUserD__55BFB948");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.PuestoIdUserUpdateNavigations).HasConstraintName("FK__Puestos__idUserU__54CB950F");
        });

        modelBuilder.Entity<RecepcionesCompra>(entity =>
        {
            entity.HasKey(e => e.RecepcionId).HasName("PK__Recepcio__219D98E09B83E79E");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Compra).WithMany(p => p.RecepcionesCompras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Recepcion__compr__32767D0B");

            entity.HasOne(d => d.Empleado).WithMany(p => p.RecepcionesCompras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Recepcion__emple__336AA144");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.RecepcionesCompraIdUserCreateNavigations).HasConstraintName("FK__Recepcion__idUse__29AC2CE0");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.RecepcionesCompraIdUserDeleteNavigations).HasConstraintName("FK__Recepcion__idUse__2B947552");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.RecepcionesCompraIdUserUpdateNavigations).HasConstraintName("FK__Recepcion__idUse__2AA05119");
        });

        modelBuilder.Entity<RolPermiso>(entity =>
        {
            entity.HasKey(e => new { e.RolId, e.PermisoId }).HasName("PK__Rol_Perm__0939B2DFCAFE5F24");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.RolPermisoIdUserCreateNavigations).HasConstraintName("FK__Rol_Permi__idUse__67DE6983");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.RolPermisoIdUserDeleteNavigations).HasConstraintName("FK__Rol_Permi__idUse__69C6B1F5");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.RolPermisoIdUserUpdateNavigations).HasConstraintName("FK__Rol_Permi__idUse__68D28DBC");

            entity.HasOne(d => d.Permiso).WithMany(p => p.RolPermisos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Rol_Permi__permi__14E61A24");

            entity.HasOne(d => d.Rol).WithMany(p => p.RolPermisos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Rol_Permi__rol_i__13F1F5EB");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("PK__Roles__CF32E443E6C54696");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.RoleIdUserCreateNavigations).HasConstraintName("FK__Roles__idUserCre__6225902D");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.RoleIdUserDeleteNavigations).HasConstraintName("FK__Roles__idUserDel__640DD89F");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.RoleIdUserUpdateNavigations).HasConstraintName("FK__Roles__idUserUpd__6319B466");
        });

        modelBuilder.Entity<SubcategoriasProducto>(entity =>
        {
            entity.HasKey(e => e.SubcategoriaId).HasName("PK__Subcateg__9CB42A34EFC91C4A");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Categoria).WithMany(p => p.SubcategoriasProductos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Subcatego__categ__1A9EF37A");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.SubcategoriasProductoIdUserCreateNavigations).HasConstraintName("FK__Subcatego__idUse__7908F585");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.SubcategoriasProductoIdUserDeleteNavigations).HasConstraintName("FK__Subcatego__idUse__7AF13DF7");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.SubcategoriasProductoIdUserUpdateNavigations).HasConstraintName("FK__Subcatego__idUse__79FD19BE");
        });

        modelBuilder.Entity<Sucursale>(entity =>
        {
            entity.HasKey(e => e.SucursalId).HasName("PK__Sucursal__3BEB7241BE1E5C90");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.SucursaleIdUserCreateNavigations).HasConstraintName("FK__Sucursale__idUse__4E1E9780");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.SucursaleIdUserDeleteNavigations).HasConstraintName("FK__Sucursale__idUse__5006DFF2");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.SucursaleIdUserUpdateNavigations).HasConstraintName("FK__Sucursale__idUse__4F12BBB9");
        });

        modelBuilder.Entity<TiposMovimiento>(entity =>
        {
            entity.HasKey(e => e.TipoMovimientoId).HasName("PK__Tipos_Mo__ABEA6413C4E1C32B");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.TiposMovimientoIdUserCreateNavigations).HasConstraintName("FK__Tipos_Mov__idUse__1E3A7A34");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.TiposMovimientoIdUserDeleteNavigations).HasConstraintName("FK__Tipos_Mov__idUse__2022C2A6");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.TiposMovimientoIdUserUpdateNavigations).HasConstraintName("FK__Tipos_Mov__idUse__1F2E9E6D");
        });

        modelBuilder.Entity<Transportista>(entity =>
        {
            entity.HasKey(e => e.TransportistaId).HasName("PK__Transpor__77963A2DA42E33E7");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.TransportistaIdUserCreateNavigations).HasConstraintName("FK__Transport__idUse__4EDDB18F");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.TransportistaIdUserDeleteNavigations).HasConstraintName("FK__Transport__idUse__50C5FA01");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.TransportistaIdUserUpdateNavigations).HasConstraintName("FK__Transport__idUse__4FD1D5C8");
        });

        modelBuilder.Entity<UbicacionesAlmacen>(entity =>
        {
            entity.HasKey(e => e.UbicacionId).HasName("PK__Ubicacio__54512829DDA900FB");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Almacen).WithMany(p => p.UbicacionesAlmacens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ubicacion__almac__2704CA5F");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.UbicacionesAlmacenIdUserCreateNavigations).HasConstraintName("FK__Ubicacion__idUse__1881A0DE");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.UbicacionesAlmacenIdUserDeleteNavigations).HasConstraintName("FK__Ubicacion__idUse__1A69E950");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.UbicacionesAlmacenIdUserUpdateNavigations).HasConstraintName("FK__Ubicacion__idUse__1975C517");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK__Usuarios__2ED7D2AFAE298E42");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Empleado).WithOne(p => p.Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuarios__emplea__1209AD79");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.InverseIdUserCreateNavigation).HasConstraintName("FK__Usuarios__idUser__5F492382");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.InverseIdUserDeleteNavigation).HasConstraintName("FK__Usuarios__idUser__61316BF4");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.InverseIdUserUpdateNavigation).HasConstraintName("FK__Usuarios__idUser__603D47BB");

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuarios__rol_id__12FDD1B2");
        });

        modelBuilder.Entity<VariantesProducto>(entity =>
        {
            entity.HasKey(e => e.VarianteId).HasName("PK__Variante__EF47B898D6E1C07A");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Acabado).WithMany(p => p.VariantesProductos).HasConstraintName("FK__Variantes__acaba__214BF109");

            entity.HasOne(d => d.Color).WithMany(p => p.VariantesProductos).HasConstraintName("FK__Variantes__color__2057CCD0");

            entity.HasOne(d => d.Estilo).WithMany(p => p.VariantesProductos).HasConstraintName("FK__Variantes__estil__22401542");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.VariantesProductoIdUserCreateNavigations).HasConstraintName("FK__Variantes__idUse__019E3B86");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.VariantesProductoIdUserDeleteNavigations).HasConstraintName("FK__Variantes__idUse__038683F8");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.VariantesProductoIdUserUpdateNavigations).HasConstraintName("FK__Variantes__idUse__02925FBF");

            entity.HasOne(d => d.Producto).WithMany(p => p.VariantesProductos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Variantes__produ__1F63A897");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.VentaId).HasName("PK__Ventas__B13508092D98E92D");

            entity.Property(e => e.DateCreate).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Cliente).WithMany(p => p.Venta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ventas__cliente___36470DEF");

            entity.HasOne(d => d.Empleado).WithMany(p => p.Venta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ventas__empleado__373B3228");

            entity.HasOne(d => d.IdUserCreateNavigation).WithMany(p => p.VentaIdUserCreateNavigations).HasConstraintName("FK__Ventas__idUserCr__2F650636");

            entity.HasOne(d => d.IdUserDeleteNavigation).WithMany(p => p.VentaIdUserDeleteNavigations).HasConstraintName("FK__Ventas__idUserDe__314D4EA8");

            entity.HasOne(d => d.IdUserUpdateNavigation).WithMany(p => p.VentaIdUserUpdateNavigations).HasConstraintName("FK__Ventas__idUserUp__30592A6F");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Venta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ventas__sucursal__382F5661");
        });

        OnModelCreatingPartial(modelBuilder);
        // Conversión global de DateTimeOffset a UTC
        var utcConverter = new ValueConverter<DateTimeOffset, DateTimeOffset>(
            value => value.ToUniversalTime(),
            value => value.ToUniversalTime()
        );

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var propertyType =
                    Nullable.GetUnderlyingType(property.ClrType)
                    ?? property.ClrType;

                if (propertyType == typeof(DateTimeOffset))
                {
                    property.SetValueConverter(utcConverter);
                }
            }
        }

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}