namespace RestauranteDAL.Models;

public class Pedido
{
    public int IdPedido { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public DateTime Data { get; set; } = DateTime.Now;
    public decimal ValorTotal { get; set; }
    public string Status { get; set; } = "Aberto";
    public int IdMesa { get; set; }

    // Campos preenchidos via VW_PedidosMesa
    public int NumeroMesa { get; set; }
    public int CapacidadeMesa { get; set; }
    public bool MesaDisponivel { get; set; }
}
