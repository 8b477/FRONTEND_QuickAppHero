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

            service.AddTransient<GetRestaurantView>();
            service.AddTransient<GetRestaurantViewModel>();

            service.AddTransient<GetOneView>();
            service.AddTransient<RestaurantByIdDetailViewModel>();

            #endregion


            #region <-------------> STAFF <------------->

            service.AddTransient<StaffRepository>();

            service.AddTransient<GetStaffView>();
            service.AddTransient<GetStaffViewModel>();

            service.AddTransient<GetDetailsStaffView>();
            service.AddTransient<StaffByIdDetailViewModel>();

            #endregion


            #region <-------------> LOGIN <------------->

            service.AddTransient<LoginRepository>();

            service.AddTransient<LoginPageView>();
            service.AddTransient<LoginViewModel>();

            #endregion


            #region <-------------> PRODUCT <------------->

            service.AddTransient<ProductRepository>();

            service.AddTransient<GetProductsView>();
            service.AddTransient<GetProductsViewModel>();

            service.AddTransient<GetProductDetail>();
            service.AddTransient<GetProductDetailViewModel>();

            #endregion



            #region <-------------> ORDER <------------->

            service.AddTransient<OrderRepository>();

            service.AddTransient<GetOrderView>();
            service.AddTransient<GetOrderViewModel>();

            #endregion


        }
    }
}
