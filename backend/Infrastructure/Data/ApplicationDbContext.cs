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

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Primero se aplican las configuraciones individuales existentes.
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly
        );

        // =========================================
        // RELACIONES 1:N - USUARIOS
        // =========================================

        // Un rol puede tener muchos usuarios.
        modelBuilder.Entity<Rol>()
            .HasMany<Usuario>()
            .WithOne()
            .HasForeignKey("IdRol")
            .OnDelete(DeleteBehavior.NoAction);

        // =========================================
        // RELACIONES 1:N - CLIENTES Y PEDIDOS
        // =========================================

        // Un cliente puede realizar muchos pedidos.
        modelBuilder.Entity<Cliente>()
            .HasMany<Pedido>()
            .WithOne()
            .HasForeignKey("IdCliente")
            .OnDelete(DeleteBehavior.NoAction);

        // Una secretaria puede registrar muchos pedidos.
        modelBuilder.Entity<Secretaria>()
            .HasMany<Pedido>()
            .WithOne()
            .HasForeignKey("IdSecretaria")
            .OnDelete(DeleteBehavior.NoAction);

        // Un pedido puede tener muchos detalles.
        modelBuilder.Entity<Pedido>()
            .HasMany<DetallePedido>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un tipo de trabajo puede aparecer en muchos detalles.
        modelBuilder.Entity<TipoTrabajo>()
            .HasMany<DetallePedido>()
            .WithOne()
            .HasForeignKey("IdTipoTrabajo")
            .OnDelete(DeleteBehavior.NoAction);

        // Un pedido puede generar muchas proformas.
        modelBuilder.Entity<Pedido>()
            .HasMany<Proforma>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un pedido puede recibir muchos pagos.
        modelBuilder.Entity<Pedido>()
            .HasMany<Pago>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un pedido puede tener muchos archivos adjuntos.
        modelBuilder.Entity<Pedido>()
            .HasMany<ArchivoAdjunto>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un pedido puede requerir muchos diseños.
        modelBuilder.Entity<Pedido>()
            .HasMany<Diseno>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un diseñador puede elaborar muchos diseños.
        modelBuilder.Entity<Disenador>()
            .HasMany<Diseno>()
            .WithOne()
            .HasForeignKey("IdUsuarioDisenador")
            .OnDelete(DeleteBehavior.NoAction);

        // Un diseño puede incluir muchos archivos adjuntos.
        modelBuilder.Entity<Diseno>()
            .HasMany<ArchivoAdjunto>()
            .WithOne()
            .HasForeignKey("IdDiseno")
            .OnDelete(DeleteBehavior.NoAction);

        // =========================================
        // RELACIONES 1:N - PRODUCCIÓN
        // =========================================

        // Un pedido puede originar muchas órdenes de trabajo.
        modelBuilder.Entity<Pedido>()
            .HasMany<OrdenTrabajo>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un administrador puede asignar muchas órdenes.
        modelBuilder.Entity<Administrador>()
            .HasMany<OrdenTrabajo>()
            .WithOne()
            .HasForeignKey("IdUsuarioAsigna")
            .OnDelete(DeleteBehavior.NoAction);

        // Un trabajador puede ejecutar muchas órdenes.
        modelBuilder.Entity<PersonalTaller>()
            .HasMany<OrdenTrabajo>()
            .WithOne()
            .HasForeignKey("IdUsuarioEjecuta")
            .OnDelete(DeleteBehavior.NoAction);

        // =========================================
        // RELACIONES 1:N - INVENTARIO
        // =========================================

        // Una orden de trabajo puede generar muchos movimientos.
        modelBuilder.Entity<OrdenTrabajo>()
            .HasMany<MovimientoInventario>()
            .WithOne()
            .HasForeignKey("IdTarea")
            .OnDelete(DeleteBehavior.NoAction);

        // Un material puede tener muchos movimientos.
        modelBuilder.Entity<Material>()
            .HasMany<MovimientoInventario>()
            .WithOne()
            .HasForeignKey("IdMaterial")
            .OnDelete(DeleteBehavior.NoAction);

        // Un trabajador puede registrar muchos movimientos.
        modelBuilder.Entity<PersonalTaller>()
            .HasMany<MovimientoInventario>()
            .WithOne()
            .HasForeignKey("IdUsuarioTaller")
            .OnDelete(DeleteBehavior.NoAction);

        // Una categoría puede clasificar muchos materiales.
        modelBuilder.Entity<CategoriaMaterial>()
            .HasMany<Material>()
            .WithOne()
            .HasForeignKey("IdCategoria")
            .OnDelete(DeleteBehavior.NoAction);

        // Un almacén puede contener muchos registros de stock.
        modelBuilder.Entity<Almacen>()
            .HasMany<StockAlmacen>()
            .WithOne()
            .HasForeignKey("IdAlmacen")
            .OnDelete(DeleteBehavior.NoAction);

        // Un material puede tener stock en muchos almacenes.
        modelBuilder.Entity<Material>()
            .HasMany<StockAlmacen>()
            .WithOne()
            .HasForeignKey("IdMaterial")
            .OnDelete(DeleteBehavior.NoAction);

        // Evita repetir un mismo material en un mismo almacén.
        modelBuilder.Entity<StockAlmacen>()
            .HasIndex("IdAlmacen", "IdMaterial")
            .IsUnique();

        // =========================================
        // RELACIONES 1:N - PROVEEDORES Y COMPRAS
        // =========================================

        // Un proveedor puede suministrar muchos registros proveedor-material.
        modelBuilder.Entity<Proveedor>()
            .HasMany<ProveedorMaterial>()
            .WithOne()
            .HasForeignKey("IdProveedor")
            .OnDelete(DeleteBehavior.NoAction);

        // Un material puede estar asociado a muchos proveedores.
        modelBuilder.Entity<Material>()
            .HasMany<ProveedorMaterial>()
            .WithOne()
            .HasForeignKey("IdMaterial")
            .OnDelete(DeleteBehavior.NoAction);

        // Un proveedor puede recibir muchas compras.
        modelBuilder.Entity<Proveedor>()
            .HasMany<Compra>()
            .WithOne()
            .HasForeignKey("IdProveedor")
            .OnDelete(DeleteBehavior.NoAction);

        // Un usuario puede registrar muchas compras.
        modelBuilder.Entity<Usuario>()
            .HasMany<Compra>()
            .WithOne()
            .HasForeignKey("IdUsuarioRegistra")
            .OnDelete(DeleteBehavior.NoAction);

        // Una compra puede contener muchos detalles.
        modelBuilder.Entity<Compra>()
            .HasMany<DetalleCompra>()
            .WithOne()
            .HasForeignKey("IdCompra")
            .OnDelete(DeleteBehavior.NoAction);

        // Un material puede aparecer en muchos detalles de compra.
        modelBuilder.Entity<Material>()
            .HasMany<DetalleCompra>()
            .WithOne()
            .HasForeignKey("IdMaterial")
            .OnDelete(DeleteBehavior.NoAction);

        // =========================================
        // RELACIONES 1:N - FINANZAS Y NOTIFICACIONES
        // =========================================

        // Un pedido puede generar muchas alertas.
        modelBuilder.Entity<Pedido>()
            .HasMany<Alerta>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un pedido puede originar muchas notificaciones.
        modelBuilder.Entity<Pedido>()
            .HasMany<NotificacionInterna>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un usuario puede recibir muchas notificaciones.
        modelBuilder.Entity<Usuario>()
            .HasMany<NotificacionInterna>()
            .WithOne()
            .HasForeignKey("IdUsuario")
            .OnDelete(DeleteBehavior.NoAction);

        // Un pedido puede tener muchos envíos de comunicación.
        modelBuilder.Entity<Pedido>()
            .HasMany<EnvioComunicacion>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un pedido puede tener muchos cambios de estado.
        modelBuilder.Entity<Pedido>()
            .HasMany<HistorialEstadoPedido>()
            .WithOne()
            .HasForeignKey("IdPedido")
            .OnDelete(DeleteBehavior.NoAction);

        // Un usuario puede realizar muchos cambios de estado.
        modelBuilder.Entity<Usuario>()
            .HasMany<HistorialEstadoPedido>()
            .WithOne()
            .HasForeignKey("IdUsuario")
            .OnDelete(DeleteBehavior.NoAction);

        // =========================================
        // RELACIONES 1:N - EQUIPOS
        // =========================================

        // Un trabajador puede ser responsable de muchos equipos.
        modelBuilder.Entity<PersonalTaller>()
            .HasMany<EquipoTaller>()
            .WithOne()
            .HasForeignKey("IdUsuarioResponsable")
            .OnDelete(DeleteBehavior.NoAction);

        // =========================================
        // RELACIONES 1:N - COMUNICACIONES
        // =========================================

        // Un usuario puede enviar muchas comunicaciones.
        modelBuilder.Entity<Usuario>()
            .HasMany<EnvioComunicacion>()
            .WithOne()
            .HasForeignKey("IdUsuarioRemitente")
            .OnDelete(DeleteBehavior.NoAction);

        // Un usuario puede recibir muchas comunicaciones directas.
        modelBuilder.Entity<Usuario>()
            .HasMany<EnvioComunicacion>()
            .WithOne()
            .HasForeignKey("IdUsuarioDestinatario")
            .OnDelete(DeleteBehavior.NoAction);

        // Un rol puede ser destinatario de muchas comunicaciones.
        modelBuilder.Entity<Rol>()
            .HasMany<EnvioComunicacion>()
            .WithOne()
            .HasForeignKey("IdRolDestino")
            .OnDelete(DeleteBehavior.NoAction);


        // =========================================
        // RELACIONES 1:1 - ESPECIALIZACIÓN DE USUARIOS
        // =========================================

        // Un usuario puede tener un registro de administrador.
        modelBuilder.Entity<Usuario>()
            .HasOne<Administrador>()
            .WithOne()
            .HasForeignKey<Administrador>("IdUsuario")
            .OnDelete(DeleteBehavior.Cascade);

        // Un usuario puede tener un registro de secretaria.
        modelBuilder.Entity<Usuario>()
            .HasOne<Secretaria>()
            .WithOne()
            .HasForeignKey<Secretaria>("IdUsuario")
            .OnDelete(DeleteBehavior.Cascade);

        // Un usuario puede tener un registro de diseñador.
        modelBuilder.Entity<Usuario>()
            .HasOne<Disenador>()
            .WithOne()
            .HasForeignKey<Disenador>("IdUsuario")
            .OnDelete(DeleteBehavior.Cascade);

        // Un usuario puede tener un registro de personal de taller.
        modelBuilder.Entity<Usuario>()
            .HasOne<PersonalTaller>()
            .WithOne()
            .HasForeignKey<PersonalTaller>("IdUsuario")
            .OnDelete(DeleteBehavior.Cascade);


        // =========================================
        // RELACIÓN 1:1 - RECIBO INTERNO Y PAGO
        // =========================================

        // Un pago puede tener un recibo interno.
        modelBuilder.Entity<Pago>()
            .HasOne<ReciboInterno>()
            .WithOne()
            .HasForeignKey<ReciboInterno>("IdPago")
            .OnDelete(DeleteBehavior.NoAction);
    }

}