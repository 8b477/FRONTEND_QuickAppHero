using Microsoft.Extensions.Logging;
using DotNet.Meteor.HotReload.Plugin;

using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;
using FRONTEND_QuickAppHero.ViewModels.LoginViewModel;
using FRONTEND_QuickAppHero.View.LoginPageView;
using FRONTEND_QuickAppHero.View.RestaurantViews;
using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;
using FRONTEND_QuickAppHero.ViewModels.StaffViewModels;
using FRONTEND_QuickAppHero.View.StaffViews;
using FRONTEND_QuickAppHero.View.ProductViews;
using FRONTEND_QuickAppHero.ViewModels.ProductViewModels;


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
            builder.Services.AddSingleton<RestaurantRepository>();
            builder.Services.AddSingleton<StaffRepository>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPageView>();
            builder.Services.AddTransient<AddViewModel>();
            builder.Services.AddTransient<GetViewModel>();
            builder.Services.AddTransient<GetView>();
            builder.Services.AddTransient<AddRestaurantViewModel>();
            builder.Services.AddTransient<GetRestaurantViewModel>();
            builder.Services.AddTransient<GetRestaurantView>();
            builder.Services.AddTransient<GetOneView>();
            builder.Services.AddTransient<RestaurantByIdDetailViewModel>();
            builder.Services.AddTransient<GetStaffViewModel>();
            builder.Services.AddTransient<GetStaffView>();


            // Login
            builder.Services.AddSingleton<LoginRepository>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPageView>();
            
            // Products
            builder.Services.AddSingleton<GetProductsView>();
            builder.Services.AddSingleton<GetProductsViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
            builder.EnableHotReload();
#endif

            return builder.Build();
        }
    }
}
