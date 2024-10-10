
using FRONTEND_QuickAppHero.View;
namespace FRONTEND_QuickAppHero
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // // Enregistrez vos routes ici
            // Routing.RegisterRoute("profile", typeof(ProfilPageView));
            // Routing.RegisterRoute("setting", typeof(SettingPageView));

            // //Restaurants views
            Routing.RegisterRoute("restaurantDetail", typeof(GetOneView));

            //Products Views

            Routing.RegisterRoute("products", typeof(GetProductsView));

            // Charge la page 'GetAllRestaurant'
            // Loaded += AppShell_Loaded;
        }


        //  la page par defaut est deffinie dans le Shell.xaml
        //  dans la tabbar
        // le code ci dessous n'est plus necessaire
        // private async void AppShell_Loaded(object sender, EventArgs e)
        // {
        //     await Dispatcher.DispatchAsync(async () =>
        //     {
        //         await GoToAsync("home");
        //     });
        // }

    }
}
