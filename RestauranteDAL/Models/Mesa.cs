namespace RestauranteDAL.Models;

public class Mesa
{
    public int IdMesa { get; set; }
    public int Numero { get; set; }
    public int Capacidade { get; set; }
    public bool Disponivel { get; set; } = true;
}
