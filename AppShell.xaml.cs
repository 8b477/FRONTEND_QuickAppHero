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
            Routing.RegisterRoute(nameof(GetView), typeof(GetView));
            Routing.RegisterRoute(nameof(ProfilPageView), typeof(ProfilPageView));
            Routing.RegisterRoute(nameof(SettingPageView), typeof(SettingPageView));
            Routing.RegisterRoute("restaurantDetail", typeof(GetOneView));
            Routing.RegisterRoute("staffList", typeof(GetStaffView));

            // Charge la page 'GetAllRestaurant'
            Loaded += AppShell_Loaded;
        }

        private async void AppShell_Loaded(object sender, EventArgs e)
        {
            await Dispatcher.DispatchAsync(async () =>
            {
                await GoToAsync("//GetView");
            });
        }
    }
}
