using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestauranteBLL.BO;
using RestauranteDAL.Models;
using System.Collections.ObjectModel;

namespace RestauranteUI.ViewModels;

public partial class PedidoViewModel : ObservableObject
{
    private readonly PedidoBO _bo = new();
    private readonly MesaBO _mesaBO = new();

    [ObservableProperty]
    private ObservableCollection<Pedido> pedidos = [];

    [ObservableProperty]
    private ObservableCollection<Mesa> mesas = [];

    [ObservableProperty]
    private Pedido? pedidoSelecionado;

    [ObservableProperty]
    private string cliente = string.Empty;

    [ObservableProperty]
    private string valorTotalTexto = string.Empty;

    [ObservableProperty]
    private string statusSelecionado = "Aberto";

    [ObservableProperty]
    private Mesa? mesaSelecionada;

    [ObservableProperty]
    private string mensagem = string.Empty;

    public List<string> StatusOpcoes { get; } = ["Aberto", "Fechado", "Cancelado"];

    [RelayCommand]
    public void Carregar()
    {
        try
        {
            Pedidos = new ObservableCollection<Pedido>(_bo.Listar());
            Mesas   = new ObservableCollection<Mesa>(_mesaBO.Listar());
        }
        catch (Exception ex)
        {
            Mensagem = $"Erro ao carregar: {ex.Message}";
        }
    }

    [RelayCommand]
    public void Salvar()
    {
        try
        {
            if (MesaSelecionada is null) { Mensagem = "Selecione uma mesa."; return; }
            if (!decimal.TryParse(ValorTotalTexto, out decimal valor))
            { Mensagem = "Valor total inválido."; return; }

            if (PedidoSelecionado is null)
            {
                var novo = new Pedido
                {
                    Cliente    = Cliente,
                    ValorTotal = valor,
                    Status     = StatusSelecionado,
                    IdMesa     = MesaSelecionada.IdMesa
                };
                _bo.Cadastrar(novo);
                Mensagem = "Pedido cadastrado com sucesso!";
            }
            else
            {
                PedidoSelecionado.Cliente    = Cliente;
                PedidoSelecionado.ValorTotal = valor;
                PedidoSelecionado.Status     = StatusSelecionado;
                PedidoSelecionado.IdMesa     = MesaSelecionada.IdMesa;
                _bo.Alterar(PedidoSelecionado);
                Mensagem = "Pedido atualizado com sucesso!";
            }

            Limpar();
            Carregar();
        }
        catch (Exception ex)
        {
            Mensagem = ex.Message;
        }
    }

    [RelayCommand]
    public void Excluir()
    {
        if (PedidoSelecionado is null) { Mensagem = "Selecione um pedido."; return; }
        try
        {
            _bo.Excluir(PedidoSelecionado.IdPedido);
            Mensagem = "Pedido excluído com sucesso!";
            Limpar();
            Carregar();
        }
        catch (Exception ex)
        {
            Mensagem = ex.Message;
        }
    }

    [RelayCommand]
    public void Selecionar(Pedido pedido)
    {
        PedidoSelecionado = pedido;
        Cliente           = pedido.Cliente;
        ValorTotalTexto   = pedido.ValorTotal.ToString("F2");
        StatusSelecionado = pedido.Status;
        MesaSelecionada   = Mesas.FirstOrDefault(m => m.IdMesa == pedido.IdMesa);
        Mensagem          = string.Empty;
    }

    [RelayCommand]
    public void Limpar()
    {
        PedidoSelecionado = null;
        Cliente           = string.Empty;
        ValorTotalTexto   = string.Empty;
        StatusSelecionado = "Aberto";
        MesaSelecionada   = null;
        Mensagem          = string.Empty;
    }
}
