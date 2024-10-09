using FRONTEND_QuickAppHero.View.ProductViews;
using FRONTEND_QuickAppHero.View.ProfilPageView;
using FRONTEND_QuickAppHero.View.RestaurantViews;
using FRONTEND_QuickAppHero.View.SettingPageView;
using FRONTEND_QuickAppHero.View.StaffViews;
namespace FRONTEND_QuickAppHero
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Enregistrez vos routes ici


            //Route qui correspondent au menu principal visible en bas après une connection réussi.
            Routing.RegisterRoute("profil", typeof(ProfilPageView));
            Routing.RegisterRoute("setting", typeof(SettingPageView));
            Routing.RegisterRoute("restaurants", typeof(GetRestaurantView));


            //Restaurants views
            Routing.RegisterRoute("restaurant/detail", typeof(GetOneView));
            Routing.RegisterRoute("restaurant/staffs", typeof(GetStaffView));
            Routing.RegisterRoute("restaurant/add", typeof(AddRestaurantView));


            //Products Views
            Routing.RegisterRoute("restaurant/product", typeof(GetProductsView));


            // Charge la page 'GetAllRestaurant' par défault quand le user est authentifier
            Loaded += AppShell_Loaded;
        }

        // Méthode lié à la redirection automatique du user authentifier sur le 'Home' qui correspond à la View GetRestaurantView.xaml
        private async void AppShell_Loaded(object sender, EventArgs e)
        {
            await Dispatcher.DispatchAsync(async () =>
            {
                await GoToAsync("restaurants");
            });
        }
    }
}
