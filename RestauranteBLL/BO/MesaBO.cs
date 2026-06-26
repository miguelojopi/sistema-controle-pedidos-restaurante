using RestauranteDAL.DAO;
using RestauranteDAL.Models;

namespace RestauranteBLL.BO;

public class MesaBO
{
    private readonly MesaDAO _dao = new();

    public int Cadastrar(Mesa mesa)
    {
        if (mesa.Numero <= 0)
            throw new ArgumentException("Número da mesa deve ser maior que zero.");
        if (mesa.Capacidade <= 0)
            throw new ArgumentException("Capacidade deve ser maior que zero.");
        if (_dao.ExisteNumero(mesa.Numero))
            throw new ArgumentException($"Já existe uma mesa com o número {mesa.Numero}.");

        return _dao.Inserir(mesa);
    }

    public void Alterar(Mesa mesa)
    {
        if (mesa.IdMesa <= 0)
            throw new ArgumentException("Mesa não identificada.");
        if (mesa.Numero <= 0)
            throw new ArgumentException("Número da mesa deve ser maior que zero.");
        if (mesa.Capacidade <= 0)
            throw new ArgumentException("Capacidade deve ser maior que zero.");
        if (_dao.ExisteNumero(mesa.Numero, mesa.IdMesa))
            throw new ArgumentException($"Já existe uma mesa com o número {mesa.Numero}.");

        _dao.Atualizar(mesa);
    }

    public void Excluir(int idMesa)
    {
        if (idMesa <= 0)
            throw new ArgumentException("Mesa não identificada.");
        if (_dao.PossuiPedidos(idMesa))
            throw new ArgumentException("Não é possível excluir esta mesa pois existem pedidos vinculados a ela.");

        _dao.Excluir(idMesa);
    }

    public Mesa? Consultar(int idMesa) => _dao.Buscar(idMesa);

    public List<Mesa> Listar() => _dao.Listar();

    public List<Mesa> ListarDisponiveis() => _dao.ListarDisponiveis();
}
