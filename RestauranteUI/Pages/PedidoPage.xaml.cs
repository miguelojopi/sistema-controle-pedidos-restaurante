using RestauranteDAL.Models;
using RestauranteUI.ViewModels;

namespace RestauranteUI.Pages;

public partial class PedidoPage : ContentPage
{
    private readonly PedidoViewModel _vm;

    public PedidoPage() : this(new PedidoViewModel()) { }

    public PedidoPage(PedidoViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.CarregarCommand.Execute(null);
    }

    private void OnPedidoSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Pedido pedido)
            _vm.SelecionarCommand.Execute(pedido);
    }

    private async void OnMensagemTapped(object? sender, EventArgs e)
    {
        await Clipboard.Default.SetTextAsync(_vm.Mensagem);
        await DisplayAlert("Copiado", "Mensagem copiada para a área de transferência.", "OK");
    }
}
