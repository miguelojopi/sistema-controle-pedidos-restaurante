using RestauranteDAL.DAO;
using RestauranteDAL.Models;

namespace RestauranteBLL.BO;

public class PedidoBO
{
    private readonly PedidoDAO _dao = new();

    private static readonly string[] StatusValidos = ["Aberto", "Fechado", "Cancelado"];

    public int Cadastrar(Pedido pedido)
    {
        if (string.IsNullOrWhiteSpace(pedido.Cliente))
            throw new ArgumentException("Nome do cliente é obrigatório.");
        if (pedido.IdMesa <= 0)
            throw new ArgumentException("Selecione uma mesa válida.");
        if (pedido.ValorTotal < 0)
            throw new ArgumentException("Valor total não pode ser negativo.");
        if (!StatusValidos.Contains(pedido.Status))
            throw new ArgumentException("Status inválido. Use: Aberto, Fechado ou Cancelado.");

        pedido.Data = DateTime.Now;
        return _dao.Inserir(pedido);
    }

    public void Alterar(Pedido pedido)
    {
        if (pedido.IdPedido <= 0)
            throw new ArgumentException("Pedido não identificado.");
        if (string.IsNullOrWhiteSpace(pedido.Cliente))
            throw new ArgumentException("Nome do cliente é obrigatório.");
        if (pedido.IdMesa <= 0)
            throw new ArgumentException("Selecione uma mesa válida.");
        if (pedido.ValorTotal < 0)
            throw new ArgumentException("Valor total não pode ser negativo.");
        if (!StatusValidos.Contains(pedido.Status))
            throw new ArgumentException("Status inválido. Use: Aberto, Fechado ou Cancelado.");

        _dao.Atualizar(pedido);
    }

    public void Excluir(int idPedido)
    {
        if (idPedido <= 0)
            throw new ArgumentException("Pedido não identificado.");

        _dao.Excluir(idPedido);
    }

    public Pedido? Consultar(int idPedido) => _dao.Buscar(idPedido);

    public List<Pedido> Listar() => _dao.Listar();

    public List<Pedido> ListarPorMesa(int idMesa) => _dao.ListarPorMesa(idMesa);
}
