using MySqlConnector;
using RestauranteDAL.Conexao;
using RestauranteDAL.Models;

namespace RestauranteDAL.DAO;

public class PedidoDAO
{
    public int Inserir(Pedido pedido)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_InserirPedido", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_cliente",     pedido.Cliente);
        cmd.Parameters.AddWithValue("p_data",        pedido.Data);
        cmd.Parameters.AddWithValue("p_valor_total", pedido.ValorTotal);
        cmd.Parameters.AddWithValue("p_status",      pedido.Status);
        cmd.Parameters.AddWithValue("p_id_mesa",     pedido.IdMesa);

        using var reader = cmd.ExecuteReader();
        reader.Read();
        return reader.GetInt32("id_pedido");
    }

    public void Atualizar(Pedido pedido)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_AtualizarPedido", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_id_pedido",   pedido.IdPedido);
        cmd.Parameters.AddWithValue("p_cliente",     pedido.Cliente);
        cmd.Parameters.AddWithValue("p_data",        pedido.Data);
        cmd.Parameters.AddWithValue("p_valor_total", pedido.ValorTotal);
        cmd.Parameters.AddWithValue("p_status",      pedido.Status);
        cmd.Parameters.AddWithValue("p_id_mesa",     pedido.IdMesa);
        cmd.ExecuteNonQuery();
    }

    public void Excluir(int idPedido)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_ExcluirPedido", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_id_pedido", idPedido);
        cmd.ExecuteNonQuery();
    }

    public Pedido? Buscar(int idPedido)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_BuscarPedido", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_id_pedido", idPedido);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return MapearPedido(reader);
    }

    public List<Pedido> Listar()
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_ListarPedidos", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };

        var lista = new List<Pedido>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearPedido(reader));
        return lista;
    }

    public List<Pedido> ListarPorMesa(int idMesa)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_ListarPedidosPorMesa", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_id_mesa", idMesa);

        var lista = new List<Pedido>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearPedido(reader));
        return lista;
    }

    private static Pedido MapearPedido(MySqlDataReader r) => new()
    {
        IdPedido       = r.GetInt32("id_pedido"),
        Cliente        = r.GetString("cliente"),
        Data           = r.GetDateTime("data"),
        ValorTotal     = r.GetDecimal("valor_total"),
        Status         = r.GetString("status"),
        IdMesa         = r.GetInt32("id_mesa"),
        NumeroMesa     = r.GetInt32("numero_mesa"),
        CapacidadeMesa = r.GetInt32("capacidade_mesa"),
        MesaDisponivel = r.GetBoolean("mesa_disponivel")
    };
}
