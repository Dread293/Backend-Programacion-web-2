namespace backend.Modules;

public class Secretaria
{
    public int UsuarioId {get; set;}
    public string? ZonaVentas { get; set; }
    public decimal? MetaMensual { get; set; }
    public Usuario Usuario { get; set; } = null!;

    // public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}