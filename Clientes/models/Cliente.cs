// Ruta: Modules/Clientes/models/Cliente.cs
namespace Backend.Modules.Clientes.Models;

public class Cliente
{
    public int IdCliente { get; set; }
    public string? Nombre { get; set; }
    public string? Empresa { get; set; }
    public string? NitCi { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
    public DateTime? FechaRegistro { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();
}
