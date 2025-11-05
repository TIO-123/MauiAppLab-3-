using Prism.DryIoc.Maui;
using Prism.Ioc;
using MauiAppLab_2_.Views.MainPage;
using MauiAppLab_2_.ViewModels.Pages;

namespace MauiAppLab_2_;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UsePrism(prism =>
            {
                prism.RegisterTypes(container =>
                {
                    container.RegisterForNavigation<MainPage, MainPageViewModel>();
                })
                .OnAppStart(async app =>
                {
                    await app.NavigateAsync("MainPage");
                });
            })
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        return builder.Build();
    }
}
