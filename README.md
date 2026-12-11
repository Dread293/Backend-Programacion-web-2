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
