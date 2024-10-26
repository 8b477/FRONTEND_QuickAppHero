using CommunityToolkit.Mvvm.Messaging;

using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;
using FRONTEND_QuickAppHero.ViewModels;


namespace FRONTEND_QuickAppHero.Services
{
    public static class DependencyInjectionService
    {
        public static void AddDependencyInjection(this IServiceCollection service)
        {

            #region <-------------> RESTAURANT <------------->

            service.AddTransient<RestaurantRepository>();

            service.AddTransient<AddRestaurantView>();
            service.AddTransient<AddRestaurantViewModel>();

            service.AddTransient<RestaurantsView>();
            service.AddTransient<RestaurantsViewModel>();

            service.AddTransient<RestaurantDetailView>();
            service.AddTransient<RestaurantDetailViewModel>();

            #endregion


            #region <-------------> STAFF <------------->

            service.AddTransient<StaffRepository>();

            service.AddTransient<StaffsView>();
            service.AddTransient<StaffsViewModel>();

            service.AddTransient<StaffDetailView>();
            service.AddTransient<StaffDetailViewModel>();

            #endregion


            #region <-------------> LOGIN <------------->

            service.AddTransient<LoginRepository>();

            service.AddTransient<LoginView>();
            service.AddTransient<LoginViewModel>();

            #endregion


            #region <-------------> PRODUCT <------------->

            service.AddTransient<ProductRepository>();

            service.AddTransient<ProductsView>();
            service.AddTransient<ProductsViewModel>();

            service.AddTransient<ProductDetailView>();
            service.AddTransient<ProductDetailViewModel>();

            #endregion


            #region <-------------> ORDER <------------->

            service.AddTransient<OrderRepository>();

            service.AddTransient<OrdersView>();
            service.AddTransient<OrderViewModel>();

            #endregion


            #region <-------------> CATEGORY <------------->

            service.AddTransient<CategoryRepository>();

            #endregion



            #region <-------------> CATEGORY <------------->

            service.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);

            #endregion
        }
    }
}
