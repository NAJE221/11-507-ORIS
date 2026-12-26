using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;

namespace VikingIsland.MAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("VikingCyr.ttf", "VikingCyr");
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("NunitoSans-SemiBold.ttf", "NunitoSansSemiBold"); 
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

#if WINDOWS
        EntryHandler.Mapper.AppendToMapping("NoBorder", (handler, view) =>
        {
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
        });
#endif

        return builder.Build();
    }
}