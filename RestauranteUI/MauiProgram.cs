using Microsoft.Extensions.Logging;
using RestauranteUI.ViewModels;

namespace RestauranteUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { });

        // ViewModels
        builder.Services.AddTransient<MesaViewModel>();
        builder.Services.AddTransient<PedidoViewModel>();

        // Pages
        builder.Services.AddTransient<Pages.MesaPage>();
        builder.Services.AddTransient<Pages.PedidoPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
