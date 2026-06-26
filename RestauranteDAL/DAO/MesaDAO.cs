using MySqlConnector;
using RestauranteDAL.Conexao;
using RestauranteDAL.Models;

namespace RestauranteDAL.DAO;

public class MesaDAO
{
    public int Inserir(Mesa mesa)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_InserirMesa", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_numero",     mesa.Numero);
        cmd.Parameters.AddWithValue("p_capacidade", mesa.Capacidade);
        cmd.Parameters.AddWithValue("p_disponivel", mesa.Disponivel ? 1 : 0);

        using var reader = cmd.ExecuteReader();
        reader.Read();
        return reader.GetInt32("id_mesa");
    }

    public void Atualizar(Mesa mesa)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_AtualizarMesa", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_id_mesa",    mesa.IdMesa);
        cmd.Parameters.AddWithValue("p_numero",     mesa.Numero);
        cmd.Parameters.AddWithValue("p_capacidade", mesa.Capacidade);
        cmd.Parameters.AddWithValue("p_disponivel", mesa.Disponivel ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public void Excluir(int idMesa)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_ExcluirMesa", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_id_mesa", idMesa);
        cmd.ExecuteNonQuery();
    }

    public Mesa? Buscar(int idMesa)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_BuscarMesa", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_id_mesa", idMesa);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return MapearMesa(reader);
    }

    public List<Mesa> Listar()
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_ListarMesas", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };

        var lista = new List<Mesa>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearMesa(reader));
        return lista;
    }

    public List<Mesa> ListarDisponiveis()
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_ListarMesasDisponiveis", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };

        var lista = new List<Mesa>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearMesa(reader));
        return lista;
    }

    public bool PossuiPedidos(int idMesa)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_MesaPossuiPedidos", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_id_mesa", idMesa);
        using var reader = cmd.ExecuteReader();
        reader.Read();
        return reader.GetInt32("total") > 0;
    }

    public bool ExisteNumero(int numero, int? ignorarIdMesa = null)
    {
        using var conn = ConexaoBD.ObterConexao();
        conn.Open();
        using var cmd = new MySqlCommand("SP_ExisteNumeroMesa", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("p_numero", numero);
        cmd.Parameters.AddWithValue("p_id_mesa", ignorarIdMesa.HasValue ? ignorarIdMesa.Value : DBNull.Value);
        using var reader = cmd.ExecuteReader();
        reader.Read();
        return reader.GetInt32("total") > 0;
    }

    private static Mesa MapearMesa(MySqlDataReader r) => new()
    {
        IdMesa    = r.GetInt32("id_mesa"),
        Numero    = r.GetInt32("numero"),
        Capacidade = r.GetInt32("capacidade"),
        Disponivel = r.GetBoolean("disponivel")
    };
}
