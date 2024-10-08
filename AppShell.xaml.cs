using FRONTEND_QuickAppHero.View.ProductViews;
using FRONTEND_QuickAppHero.View.ProfilPageView;
using FRONTEND_QuickAppHero.View.RestaurantViews;
using FRONTEND_QuickAppHero.View.SettingPageView;

namespace FRONTEND_QuickAppHero
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Enregistrez vos routes ici
            Routing.RegisterRoute(nameof(ProfilPageView), typeof(ProfilPageView));
            Routing.RegisterRoute(nameof(SettingPageView), typeof(SettingPageView));

            //Restaurants views
            Routing.RegisterRoute(nameof(GetRestaurantView), typeof(GetRestaurantView));
            Routing.RegisterRoute(nameof(GetOneView), typeof(GetOneView));

            //Products Views
            Routing.RegisterRoute(nameof(GetProductsView), typeof(GetProductsView));
            // Routing.RegisterRoute("/getProductsView", typeof(GetProductsView));

            // Charge la page 'GetAllRestaurant'
            Loaded += AppShell_Loaded;
        }

        private async void AppShell_Loaded(object sender, EventArgs e)
        {
            await Dispatcher.DispatchAsync(async () =>
            {
                await GoToAsync($"{nameof(GetRestaurantView)}");
            });
        }
    }
}
