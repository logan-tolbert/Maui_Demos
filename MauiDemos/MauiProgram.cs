using CommunityToolkit.Maui;
using MauiDemos.Popups;
using MauiDemos.ViewModels;
using Microsoft.Extensions.Logging;

namespace MauiDemos
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .RegisterPopups();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

        private static MauiAppBuilder RegisterPopups(this MauiAppBuilder builder)
        {
            builder.Services.AddTransientPopup<KeypadModal, KeypadViewModel>();
            return builder;
        }
    }

}
