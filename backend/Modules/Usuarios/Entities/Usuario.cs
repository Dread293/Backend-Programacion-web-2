namespace backend.Modules;

public class Usuario
{
    public int UsuarioId {get; set;}
    public string? Nombre { get; set; }
    public string? Correo { get; set; }
    public string?  Telefono { get; set; }
    public string? Contrasena { get; set; }
    public string? Estado { get; set; }
    public DateTimeOffset? UltimoAcceso { get; set; }
    public int? RolId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Rol? Rol { get; set; }
     public Administrador? Administrador { get; set; }
    public Secretaria? Secretaria { get; set; }
    public Disenador? Disenador { get; set; }
    public PersonalTaller? PersonalTaller { get; set; }

    public ICollection<NotificacionInterna>Notificaciones {get; set;}=new List<NotificacionInterna>();
    public ICollection<Compra>Compras {get; set;}=new List<Compra>();
    public ICollection<HistorialEstadoPedido> HistorialEstados { get; set; } = new List<HistorialEstadoPedido>();
    public ICollection<EnvioComunicacion> EnviosEnviados { get; set; } = new List<EnvioComunicacion>();
    public ICollection<EnvioComunicacion> EnviosRecibidos { get; set; } = new List<EnvioComunicacion>();
    public ICollection<LecturaEnvio> LecturasEnvios { get; set; } = new List<LecturaEnvio>();
}
