using FRONTEND_QuickAppHero.View;
namespace FRONTEND_QuickAppHero
{
    public partial class AppShell : Shell
    {
        private bool _isReset = false;
        public AppShell()
        {
            InitializeComponent();


            // Routing.RegisterRoute("restaurantDetail", typeof(GetOneView));
            // Routing.RegisterRoute("staffList", typeof(GetStaffView));
            //Route qui correspondent au menu principal visible en bas après une connection réussi.


            //Restaurants views
            Routing.RegisterRoute("detail", typeof(GetOneView));
            Routing.RegisterRoute("staffs", typeof(GetStaffView));
            Routing.RegisterRoute("add", typeof(AddRestaurantView));

            //Products Views
            Routing.RegisterRoute("product", typeof(GetProductsView));

            // Abonement de HandleIsNavigating a l'evenement Navigating
            this.Navigating += HandleIsNavigating;
        }
        
        private async void HandleIsNavigating(object sender, ShellNavigatingEventArgs e)
        {
            var thisInstance = this;
            if (thisInstance.CurrentItem is not null)
            {
                var homeOriginalString = "restaurants";

                // 1. est ce que la source de navigation est provoquer par la tabBar?
                var isTabBarEvent = e.Source is ShellNavigationSource.ShellSectionChanged || e.Source is ShellNavigationSource.ShellSectionChanged;

                // 2. est ce que target contient homeOriginalString (-1 == false)
                var homeIsTarget = e.Target.Location.OriginalString.Contains(homeOriginalString);

                // 3. si je clique sur la tabBar et que c'est restaurants
                if (isTabBarEvent && !_isReset && homeIsTarget)
                {
                    // _isReset explications 1*
                    e.Cancel();
                    _isReset = true;
                    await Shell.Current.GoToAsync("///restaurants");
                    _isReset = false;
                }
            }

        }

    }
}
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
///////////////////////////////////// 1* Explication de l'utilisation de _isReset //////////////////////////////////////////////////////////////
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//                                                                                                                                            //
// Lorsque vous sélectionnez l'onglet "Home" dans votre application MAUI utilisant                                                            //  
// le Shell, plusieurs événements se produisent :                                                                                             //
//                                                                                                                                            //
// Premier Appel : L'utilisateur sélectionne l'onglet "Home",                                                                                 //
//                 ce qui déclenche l'événement Navigating.                                                                                   //
//                                                                                                                                            //  
// Deuxième Appel : À l'intérieur de OnShellNavigating,                                                                                       //
//                  vous annulez la navigation et initiez une nouvelle navigation programmée vers ///restaurants en appelant GoToAsync.       //
//                  Cette navigation programmée déclenche à nouveau l'événement Navigating.                                                   //
//                                                                                                                                            //
// Le fait de metre un _isReset a true enpeche de rentrer plus d'une fois dans la condition dans le cas contraire on rentre dans une          //
// boucle infinie.                                                                                                                            //
// pour resumer on va rentrer dans HandleIsNavigating a l'infinie a cause de .GoToAsync()                                                     //
//                                                                                                                                            //
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////