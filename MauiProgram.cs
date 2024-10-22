using DotNet.Meteor.HotReload.Plugin;
using FRONTEND_QuickAppHero.Services;
using Microsoft.Extensions.Logging;

using Mopups.Hosting;

namespace FRONTEND_QuickAppHero
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                //nee read more link below
                //https://github.com/CommunityToolkit/Maui
                // Initialize the .NET MAUI Community Toolkit by adding the below line of code
                //.UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .ConfigureMopups(); // <--

            DependencyInjectionService.AddDependencyInjection(builder.Services);

#if DEBUG
            builder.Logging.AddDebug();
            builder.EnableHotReload();
#endif

            return builder.Build();
        }
    }
}

//https://github.com/jsuarezruiz/awesome-dotnet-maui#ui