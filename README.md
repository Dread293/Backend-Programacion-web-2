# Backend-Programacion-web-2

Backend de un sistema de gestión para un taller de letreros (Viza Design), desarrollado con ASP.NET Core y arquitectura modular.
## Tecnologías usadas

| Tecnología | Descripción |
| --- | --- |
| **C#** | Lenguaje de programación principal |
| **ASP.NET Core 10** (.NET 10) | Framework para construir APIs  (Web API) |
| **PostgreSQL** | Base de datos relacional |
| **Entity Framework Core** | ORM para el acceso a datos |
| **Npgsql** | Proveedor de PostgreSQL para EF Core |
| **OAuth 2.0** | Protocolo de autenticación con proveedores externos |
| **AspNet.Security.OAuth.GitHub** | Login con GitHub |
| **AspNet.Security.OAuth.Discord** | Login con Discord |
| **Microsoft.AspNetCore.Authentication.Google** | Login con Google |
| **DotNetEnv** | Carga de variables de entorno desde el archivo `.env` |
| **Scalar.AspNetCore** | Documentación interactiva de la API (OpenAPI) |
| **Microsoft.AspNetCore.OpenApi** | Generación del documento OpenAPI |

## Arquitectura

El proyecto sigue una arquitectura **modular**, separando cada área del sistema en su propio módulo:



## 👥 Integrantes y División de Módulos — Grupo 4

### Módulos Asignados

| Persona | Integrante | Módulos | Tablas | Total |
| :---: | :--- | :--- | :--- | :---: |
| **1** | **Carlos Abraham Viza Huarachi** | Autenticación, Usuarios (e Infrastructure y Shared) | `rol`, `usuario`, `administrador`, `secretaria`, `disenador`, `personal_taller` | 6 |
| **2** | **Gabriel Elvis Solano Cruz** | Clientes, Pedidos | `cliente`, `pedido`, `detalle_pedido`, `proforma`, `historial_estado_pedido` | 5 |
| **3** | **Melany Abel Peralta** | Diseños, Producción, Equipos | `diseno`, `archivo_adjunto`, `orden_trabajo`, `tipo_trabajo`, `equipo_taller` | 5 |
| **4** | **Liz Katherin Castro Arenas** | Inventario | `material`, `categoria_material`, `movimiento_inventario`, `almacen`, `stock_almacen` | 5 |
| **5** | **Mihael Rodrigo Calvetty Maigua** | Proveedores, Compras (y Reportes) | `proveedor`, `proveedor_material`, `compra`, `detalle_compra` | 4 |
| **6** | **Yeltsin Pool Sardina Bautista** | Finanzas, Comunicaciones, Notificaciones | `pago`, `recibo_interno`, `envio_comunicacion`, `notificacion_interna`, `alerta` | 5 |


1. Carlos: autenticación y usuarios
AuthController: iniciar sesión y cambiar contraseña. Tabla: usuario.
OAuthController (ya existe): iniciar sesión con proveedores externos. Tabla: usuario.
UsuarioController: CRUD de usuarios, asignar rol y registrar sus datos según el cargo. Tablas: usuario, administrador, secretaria, disenador y personal_taller.
RolController: CRUD de roles. Tabla: rol.
2. Gabriel: clientes y pedidos
ClienteController: CRUD de clientes y ver sus pedidos. Tabla: cliente.
PedidoController: CRUD de pedidos, sus detalles y cambios de estado con historial. Tablas: pedido, detalle_pedido e historial_estado_pedido.
ProformaController: generar, consultar y actualizar proformas. Tabla: proforma.
3. Melany: diseños, producción y equipos
DisenoController: registrar diseños, asignar diseñador y adjuntar archivos. Tablas: diseno y archivo_adjunto.
OrdenTrabajoController: crear órdenes, asignar ejecutor y actualizar avance. Tabla: orden_trabajo.
TipoTrabajoController: CRUD de tipos de trabajo. Tabla: tipo_trabajo.
EquipoTallerController: CRUD de equipos y responsable. Tabla: equipo_taller.
4. Liz: inventario
MaterialController: CRUD de materiales. Tabla: material.
CategoriaMaterialController: CRUD de categorías. Tabla: categoria_material.
AlmacenController: CRUD de almacenes y consulta de stock. Tablas: almacen y stock_almacen.
MovimientoInventarioController: entradas, salidas e historial, sin permitir stock negativo. Tablas: movimiento_inventario y stock_almacen (para actualizar el stock).
5. Mihael: proveedores, compras y reportes
ProveedorController : proveedores y los materiales que ofrecen. Tablas: proveedor y proveedor_material.
CompraController : compras y sus detalles. Tablas: compra y detalle_compra.
ReportesController: solo consulta, no tiene tablas propias. Lee de pedido, pago, compra y material/stock_almacen.
6. Yeltsin: finanzas y comunicaciones
PagoController: registrar pagos, actualizar saldo y emitir recibo. Tablas: pago y recibo_interno.
EnvioComunicacionController: enviar comunicaciones a un usuario o un rol. Tabla: envio_comunicacion.
NotificacionController: listar notificaciones y marcarlas como leídas. Tabla: notificacion_interna.
AlertaController: crear y atender alertas de pedidos. Tabla: alerta.
