namespace backend.Modules;

public class Rol
{
    public int RolId {get; set;}
    public string Nombre {get; set;}
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    public ICollection<Usuario>Usuarios { get; set; }=new List<Usuario>();

    // public ICollection<EnvioComunicacion>Envios {get; set; }=new List<EnvioComunicacion>();

}