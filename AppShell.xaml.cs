
using FRONTEND_QuickAppHero.View;
namespace FRONTEND_QuickAppHero
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();


            // Routing.RegisterRoute("restaurantDetail", typeof(GetOneView));
            // Routing.RegisterRoute("staffList", typeof(GetStaffView));
            //Route qui correspondent au menu principal visible en bas après une connection réussi.
          

            //Restaurants views
            Routing.RegisterRoute("restaurant/detail", typeof(GetOneView));
            Routing.RegisterRoute("restaurant/staffs", typeof(GetStaffView));
            Routing.RegisterRoute("restaurant/add", typeof(AddRestaurantView));

            //Products Views
            Routing.RegisterRoute("restaurant/product", typeof(GetProductsView));

            // Charge la page 'GetAllRestaurant'
            // Charge la page 'GetAllRestaurant' par défault quand le user est authentifier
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
