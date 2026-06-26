using RestauranteDAL.Models;
using RestauranteUI.ViewModels;

namespace RestauranteUI.Pages;

public partial class MesaPage : ContentPage
{
    private readonly MesaViewModel _vm;

    public MesaPage() : this(new MesaViewModel()) { }

    public MesaPage(MesaViewModel vm)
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

    private void OnMesaSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Mesa mesa)
            _vm.SelecionarCommand.Execute(mesa);
    }

    private async void OnMensagemTapped(object? sender, EventArgs e)
    {
        await Clipboard.Default.SetTextAsync(_vm.Mensagem);
        await DisplayAlert("Copiado", "Mensagem copiada para a área de transferência.", "OK");
    }
}
