using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestauranteBLL.BO;
using RestauranteDAL.Models;
using System.Collections.ObjectModel;

namespace RestauranteUI.ViewModels;

public partial class MesaViewModel : ObservableObject
{
    private readonly MesaBO _bo = new();

    [ObservableProperty]
    private ObservableCollection<Mesa> mesas = [];

    [ObservableProperty]
    private Mesa? mesaSelecionada;

    [ObservableProperty]
    private string numeroTexto = string.Empty;

    [ObservableProperty]
    private string capacidadeTexto = string.Empty;

    [ObservableProperty]
    private bool disponivel = true;

    [ObservableProperty]
    private string mensagem = string.Empty;

    [RelayCommand]
    public void Carregar()
    {
        try
        {
            Mesas = new ObservableCollection<Mesa>(_bo.Listar());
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
            if (!int.TryParse(NumeroTexto, out int numero))
            { Mensagem = "Número inválido."; return; }
            if (!int.TryParse(CapacidadeTexto, out int capacidade))
            { Mensagem = "Capacidade inválida."; return; }

            if (MesaSelecionada is null)
            {
                var nova = new Mesa { Numero = numero, Capacidade = capacidade, Disponivel = Disponivel };
                _bo.Cadastrar(nova);
                Mensagem = "Mesa cadastrada com sucesso!";
            }
            else
            {
                MesaSelecionada.Numero = numero;
                MesaSelecionada.Capacidade = capacidade;
                MesaSelecionada.Disponivel = Disponivel;
                _bo.Alterar(MesaSelecionada);
                Mensagem = "Mesa atualizada com sucesso!";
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
        if (MesaSelecionada is null) { Mensagem = "Selecione uma mesa."; return; }
        try
        {
            _bo.Excluir(MesaSelecionada.IdMesa);
            Mensagem = "Mesa excluída com sucesso!";
            Limpar();
            Carregar();
        }
        catch (Exception ex)
        {
            Mensagem = ex.Message;
        }
    }

    [RelayCommand]
    public void Selecionar(Mesa mesa)
    {
        MesaSelecionada = mesa;
        NumeroTexto = mesa.Numero.ToString();
        CapacidadeTexto = mesa.Capacidade.ToString();
        Disponivel = mesa.Disponivel;
        Mensagem = string.Empty;
    }

    [RelayCommand]
    public void Limpar()
    {
        MesaSelecionada = null;
        NumeroTexto = string.Empty;
        CapacidadeTexto = string.Empty;
        Disponivel = true;
        Mensagem = string.Empty;
    }
}
