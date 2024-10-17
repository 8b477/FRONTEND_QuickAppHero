using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;
using FRONTEND_QuickAppHero.ViewModels;


namespace FRONTEND_QuickAppHero.Services
{
    public static class DependencyInjectionService
    {
        public static void AddDependencyInjection(this IServiceCollection service)
        {
            // Restaurant
            service.AddTransient<RestaurantRepository>();
            service.AddTransient<AddRestaurantViewModel>();
            service.AddTransient<GetRestaurantViewModel>();
            service.AddTransient<GetRestaurantView>();
            service.AddTransient<RestaurantByIdDetailViewModel>();
            service.AddTransient<GetOneView>();



            // Staff
            service.AddTransient<StaffRepository>();
            service.AddTransient<GetStaffViewModel>();
            service.AddTransient<GetStaffView>();
            service.AddTransient<StaffByIdDetailViewModel>();
            service.AddTransient<GetDetailsStaffView>();


            // Login
            service.AddTransient<LoginRepository>();
            service.AddTransient<LoginViewModel>();
            service.AddTransient<LoginPageView>();
            service.AddTransient<LoginViewModel>();
            service.AddTransient<LoginPageView>();



            // Products
            service.AddTransient<GetProductsView>();
            service.AddTransient<GetProductsViewModel>();
            //service.AddTransient<GetProductDetailViewModel>();
            //service.AddTransient<GetProductDetail>();



            // POPUP / MODAL
            service.AddTransient<ModifierStaffPopup>();
            //service.AddTransient<ModifierProductPopup>();
        }
    }
}
