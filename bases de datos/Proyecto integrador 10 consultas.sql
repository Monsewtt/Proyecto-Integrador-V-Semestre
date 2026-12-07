/*Consulta 1*/
SELECT
    producto_id,
    nombre,
    descripcion
FROM Productos
WHERE isActive = 1;

/*Consulta 2*/
SELECT
    v.variante_id,
    v.producto_id,
    c.nombre AS color
FROM Variantes_Producto v
LEFT JOIN Colores c
    ON v.color_id = c.color_id;

/*Consulta 3*/
SELECT
    a.almacen_id,
    v.variante_id,
    i.cantidad_disponible
FROM Inventario i
INNER JOIN Almacenes a
    ON i.almacen_id = a.almacen_id
INNER JOIN Variantes_Producto v
    ON i.variante_id = v.variante_id;

/*Consulta 4*/
SELECT
    c.cliente_id,
    p.nombre,
    p.apellido_paterno
FROM Clientes c
INNER JOIN Personas p
    ON c.cliente_id = p.persona_id;

/*Consulta 5*/
SELECT
    c.compra_id,
    p.nombre AS proveedor,
    c.fecha_compra
FROM Compras c
INNER JOIN Proveedores p
    ON c.proveedor_id = p.proveedor_id;

/*Consulta 6*/
SELECT
    v.venta_id,
    p.nombre,
    p.apellido_paterno,
    v.fecha_venta,
    v.total
FROM Ventas v
INNER JOIN Clientes c
    ON v.cliente_id = c.cliente_id
INNER JOIN Personas p
    ON c.cliente_id = p.persona_id;

/*Consulta 7*/
SELECT
    sucursal_id,
    COUNT(*) AS numero_ventas,
    SUM(total) AS total_ventas
FROM Ventas
GROUP BY sucursal_id;

/*Consulta 8*/
SELECT
    p.producto_id,
    p.nombre AS producto,
    d.descuento_id,
    d.nombre AS descuento
FROM Productos p
INNER JOIN Producto_Descuento pd
    ON p.producto_id = pd.producto_id
INNER JOIN Descuentos d
    ON pd.descuento_id = d.descuento_id;

/*Consulta 9*/
SELECT
    d.devolucion_id,
    e.empleado_id,
    p.nombre,
    p.apellido_paterno,
    d.fecha_devolucion
FROM Devoluciones d
INNER JOIN Empleados e
    ON d.empleado_id = e.empleado_id
INNER JOIN Personas p
    ON e.empleado_id = p.persona_id;

/*Consulta 10*/
SELECT
    cuenta_id,
    venta_id,
    saldo_pendiente
FROM Cuentas_Por_Cobrar
WHERE saldo_pendiente > 0;