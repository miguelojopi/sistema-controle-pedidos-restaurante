using MySqlConnector;

namespace RestauranteDAL.Conexao;

public static class ConexaoBD
{
    private static string _connectionString =
        "Server=127.0.0.1;Port=3307;Database=RestauranteDB;User=restaurante;Password=rest1234;";

    public static MySqlConnection ObterConexao()
    {
        return new MySqlConnection(_connectionString);
    }
}
