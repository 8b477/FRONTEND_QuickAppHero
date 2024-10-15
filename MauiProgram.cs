using DotNet.Meteor.HotReload.Plugin;
using FRONTEND_QuickAppHero.Services;
using Microsoft.Extensions.Logging;

namespace FRONTEND_QuickAppHero
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            DependencyInjectionService.AddDependencyInjection(builder.Services);

#if DEBUG
            builder.Logging.AddDebug();
            builder.EnableHotReload();
#endif

            return builder.Build();
        }
    }
}
