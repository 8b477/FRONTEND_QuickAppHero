using Microsoft.Extensions.Logging;
using DotNet.Meteor.HotReload.Plugin;

using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;
using FRONTEND_QuickAppHero.ViewModels.LoginViewModel;
using FRONTEND_QuickAppHero.View.LoginPageView;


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
            builder.Services.AddSingleton<DialogService>();
            builder.Services.AddSingleton<LoginRepository>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPageView>();

#if DEBUG
            builder.Logging.AddDebug();
            builder.EnableHotReload();
#endif

            return builder.Build();
        }
    }
}
