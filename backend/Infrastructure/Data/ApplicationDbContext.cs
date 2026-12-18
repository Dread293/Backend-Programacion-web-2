using backend.Modules;

using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Usuarios
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Administrador> Administradores => Set<Administrador>();
    public DbSet<Secretaria> Secretarias => Set<Secretaria>();
    public DbSet<Disenador> Disenadores => Set<Disenador>();
    public DbSet<PersonalTaller> PersonalesTaller => Set<PersonalTaller>();

    // Clientes
    public DbSet<Cliente> Clientes => Set<Cliente>();

    // Pedidos
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();
    public DbSet<Proforma> Proformas => Set<Proforma>();
    public DbSet<HistorialEstadoPedido> HistorialesEstadoPedido => Set<HistorialEstadoPedido>();

    // Disenos
    public DbSet<Diseno> Disenos => Set<Diseno>();
    public DbSet<ArchivoAdjunto> ArchivosAdjuntos => Set<ArchivoAdjunto>();

    // Produccion
    public DbSet<OrdenTrabajo> OrdenesTrabajo => Set<OrdenTrabajo>();
    public DbSet<TipoTrabajo> TiposTrabajo => Set<TipoTrabajo>();

    // Equipos
    public DbSet<EquipoTaller> EquiposTaller => Set<EquipoTaller>();

    // Inventario
    public DbSet<Material> Materiales => Set<Material>();
    public DbSet<CategoriaMaterial> CategoriasMaterial => Set<CategoriaMaterial>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<Almacen> Almacenes => Set<Almacen>();
    public DbSet<StockAlmacen> StocksAlmacen => Set<StockAlmacen>();

    // Proveedores
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<ProveedorMaterial> ProveedorMateriales => Set<ProveedorMaterial>();

    // Compras
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();

    // Finanzas
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<ReciboInterno> RecibosInternos => Set<ReciboInterno>();

    // Comunicaciones
    public DbSet<EnvioComunicacion> EnviosComunicacion => Set<EnvioComunicacion>();

    // Notificaciones
    public DbSet<NotificacionInterna> NotificacionesInternas => Set<NotificacionInterna>();
    public DbSet<Alerta> Alertas => Set<Alerta>();
    public DbSet<LecturaEnvio> LecturasEnvios => Set<LecturaEnvio>();

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // ===== CLAVES PRIMARIAS =====
        modelBuilder.Entity<Rol>().HasKey(x => x.RolId);
        modelBuilder.Entity<Usuario>().HasKey(x => x.UsuarioId);
        modelBuilder.Entity<Administrador>().HasKey(x => x.UsuarioId);
        modelBuilder.Entity<Secretaria>().HasKey(x => x.UsuarioId);
        modelBuilder.Entity<Disenador>().HasKey(x => x.UsuarioId);
        modelBuilder.Entity<PersonalTaller>().HasKey(x => x.UsuarioId);
        modelBuilder.Entity<Cliente>().HasKey(x => x.IdCliente);
        modelBuilder.Entity<Pedido>().HasKey(x => x.IdPedido);
        modelBuilder.Entity<DetallePedido>().HasKey(x => x.IdDetalle);
        modelBuilder.Entity<Proforma>().HasKey(x => x.IdProforma);
        modelBuilder.Entity<HistorialEstadoPedido>().HasKey(x => x.IdHistorial);
        modelBuilder.Entity<Diseno>().HasKey(x => x.IdDiseno);
        modelBuilder.Entity<ArchivoAdjunto>().HasKey(x => x.IdArchivo);
        modelBuilder.Entity<OrdenTrabajo>().HasKey(x => x.IdTarea);
        modelBuilder.Entity<TipoTrabajo>().HasKey(x => x.IdTipoTrabajo);
        modelBuilder.Entity<EquipoTaller>().HasKey(x => x.IdEquipo);
        modelBuilder.Entity<Material>().HasKey(x => x.IdMaterial);
        modelBuilder.Entity<CategoriaMaterial>().HasKey(x => x.IdCategoria);
        modelBuilder.Entity<MovimientoInventario>().HasKey(x => x.IdMovimiento);
        modelBuilder.Entity<Almacen>().HasKey(x => x.IdAlmacen);
        modelBuilder.Entity<MovimientoInventario>()
            .HasOne(x => x.Almacen)
            .WithMany(p => p.Movimientos)
            .HasForeignKey(x => x.IdAlmacen)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<StockAlmacen>().HasKey(x => x.IdStock);
        modelBuilder.Entity<Proveedor>().HasKey(x => x.ProveedorId);
        modelBuilder.Entity<ProveedorMaterial>().HasKey(x => x.ProveedorMaterialId);
        modelBuilder.Entity<Compra>().HasKey(x => x.CompraId);
        modelBuilder.Entity<DetalleCompra>().HasKey(x => x.DetalleCompraId);
        modelBuilder.Entity<Pago>().HasKey(x => x.IdPago);
        modelBuilder.Entity<ReciboInterno>().HasKey(x => x.IdRecibo);
        modelBuilder.Entity<EnvioComunicacion>().HasKey(x => x.IdEnvio);
        modelBuilder.Entity<LecturaEnvio>().HasKey(x => new { x.IdEnvio, x.IdUsuario });
        modelBuilder.Entity<NotificacionInterna>().HasKey(x => x.IdNotificacion);
        modelBuilder.Entity<Alerta>().HasKey(x => x.IdAlerta);

        // ===== RELACIONES 1:N =====
        modelBuilder.Entity<Usuario>()
            .HasOne(x => x.Rol)
            .WithMany(p => p.Usuarios)
            .HasForeignKey(x => x.RolId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Pedido>()
            .HasOne(x => x.Cliente)
            .WithMany(p => p.Pedido)
            .HasForeignKey(x => x.IdCliente)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Pedido>()
            .HasOne(x => x.Secretaria)
            .WithMany(p => p.Pedidos)
            .HasForeignKey(x => x.IdSecretaria)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DetallePedido>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Detalles)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DetallePedido>()
            .HasOne(x => x.TipoTrabajo)
            .WithMany(p => p.Detalles)
            .HasForeignKey(x => x.IdTipoTrabajo)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Proforma>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Proformas)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Pago>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Pagos)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ArchivoAdjunto>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Archivos)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ArchivoAdjunto>()
            .HasOne(x => x.Diseno)
            .WithMany(p => p.Archivos)
            .HasForeignKey(x => x.IdDiseno)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Diseno>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Disenos)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Diseno>()
            .HasOne(x => x.Disenador)
            .WithMany(p => p.Disenos)
            .HasForeignKey(x => x.IdUsuarioDisenador)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<HistorialEstadoPedido>()
            .HasOne(x => x.Pedidos)
            .WithMany(p => p.Historial)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<HistorialEstadoPedido>()
            .HasOne(x => x.Usuarios)
            .WithMany(p => p.HistorialEstados)
            .HasForeignKey(x => x.IdUsuario)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<OrdenTrabajo>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Ordenes)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<OrdenTrabajo>()
            .HasOne(x => x.Asignador)
            .WithMany(p => p.OrdenesTrabajo)
            .HasForeignKey(x => x.IdUsuarioAsigna)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<OrdenTrabajo>()
            .HasOne(x => x.Ejecutor)
            .WithMany(p => p.OrdenesTrabajo)
            .HasForeignKey(x => x.IdUsuarioEjecuta)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<EquipoTaller>()
            .HasOne(x => x.Responsable)
            .WithMany(p => p.Equipos)
            .HasForeignKey(x => x.IdUsuarioResponsable)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Material>()
            .HasOne(x => x.Categoria)
            .WithMany(p => p.Materiales)
            .HasForeignKey(x => x.IdCategoria)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<MovimientoInventario>()
            .HasOne(x => x.OrdenTrabajo)
            .WithMany(p => p.Movimientos)
            .HasForeignKey(x => x.IdTarea)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<MovimientoInventario>()
            .HasOne(x => x.Material)
            .WithMany(p => p.Movimientos)
            .HasForeignKey(x => x.IdMaterial)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<MovimientoInventario>()
            .HasOne(x => x.PersonalTaller)
            .WithMany(p => p.MovimientosInventario)
            .HasForeignKey(x => x.IdUsuarioTaller)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<StockAlmacen>()
            .HasOne(x => x.Almacen)
            .WithMany(p => p.Stocks)
            .HasForeignKey(x => x.IdAlmacen)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<StockAlmacen>()
            .HasOne(x => x.Material)
            .WithMany(p => p.Stocks)
            .HasForeignKey(x => x.IdMaterial)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ProveedorMaterial>()
            .HasOne(x => x.Proveedor)
            .WithMany(p => p.ProveedorMateriales)
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ProveedorMaterial>()
            .HasOne(x => x.Material)
            .WithMany(p => p.Proveedores)
            .HasForeignKey(x => x.MaterialId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Compra>()
            .HasOne(x => x.Proveedor)
            .WithMany()
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Compra>()
            .HasOne(x => x.Usuario)
            .WithMany(p => p.Compras)
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DetalleCompra>()
            .HasOne(x => x.Compra)
            .WithMany(p => p.DetallesCompras)
            .HasForeignKey(x => x.CompraId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DetalleCompra>()
            .HasOne(x => x.Material)
            .WithMany(p => p.DetallesCompra)
            .HasForeignKey(x => x.MaterialId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Alerta>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Alertas)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NotificacionInterna>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Notificaciones)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NotificacionInterna>()
            .HasOne(x => x.Usuario)
            .WithMany(p => p.Notificaciones)
            .HasForeignKey(x => x.IdUsuario)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NotificacionInterna>()
            .HasOne(x => x.EnvioComunicacion)
            .WithMany(p => p.NotificacionesInternas)
            .HasForeignKey(x => x.IdEnvio)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<EnvioComunicacion>()
            .HasOne(x => x.Pedido)
            .WithMany(p => p.Comunicaciones)
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<EnvioComunicacion>()
            .HasOne(x => x.Remitente)
            .WithMany(p => p.EnviosEnviados)
            .HasForeignKey(x => x.IdUsuarioRemitente)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<EnvioComunicacion>()
            .HasOne(x => x.UsuarioDestinatario)
            .WithMany(p => p.EnviosRecibidos)
            .HasForeignKey(x => x.IdUsuarioDestinatario)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<EnvioComunicacion>()
            .HasOne(x => x.RolDestino)
            .WithMany(p => p.Envios)
            .HasForeignKey(x => x.IdRolDestino)
            .OnDelete(DeleteBehavior.NoAction);
        // Lecturas individuales de comunicaciones
        modelBuilder.Entity<LecturaEnvio>()
            .HasOne(x => x.EnvioComunicacion)
            .WithMany(p => p.Lecturas)
            .HasForeignKey(x => x.IdEnvio)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<LecturaEnvio>()
            .HasOne(x => x.Usuario)
            .WithMany(p => p.LecturasEnvios)
            .HasForeignKey(x => x.IdUsuario)
            .OnDelete(DeleteBehavior.NoAction);

        // ===== RELACIONES 1:1 =====
        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Administrador)
            .WithOne(x => x.Usuario)
            .HasForeignKey<Administrador>(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Secretaria)
            .WithOne(x => x.Usuario)
            .HasForeignKey<Secretaria>(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Disenador)
            .WithOne(x => x.Usuario)
            .HasForeignKey<Disenador>(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.PersonalTaller)
            .WithOne(x => x.Usuario)
            .HasForeignKey<PersonalTaller>(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Recibo)
            .WithOne(r => r.Pago)
            .HasForeignKey<ReciboInterno>(r => r.IdPago)
            .OnDelete(DeleteBehavior.NoAction);

        // ===== ÃNDICES ÃšNICOS =====
        modelBuilder.Entity<StockAlmacen>().HasIndex(x => new { x.IdAlmacen, x.IdMaterial }).IsUnique();
        modelBuilder.Entity<CategoriaMaterial>().HasIndex(x => x.Nombre).IsUnique();
        modelBuilder.Entity<Compra>().HasIndex(x => x.Numero).IsUnique();
        modelBuilder.Entity<EquipoTaller>().HasIndex(x => x.Codigo).IsUnique();
    }
}
