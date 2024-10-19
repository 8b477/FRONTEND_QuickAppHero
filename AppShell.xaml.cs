using FRONTEND_QuickAppHero.View;

namespace FRONTEND_QuickAppHero
{
    public partial class AppShell : Shell
    {
        private bool isResetting = false;
        public AppShell()
        {
            InitializeComponent();
            AddRoutes();
        }



        /// <summary>
        /// Enregistre les routes de navigation pour les différentes vues de l'application.
        /// Permet la navigation vers ces vues via Shell.GoToAsync().
        /// </summary>
        private static void AddRoutes()
        {
            Routing.RegisterRoute("restaurant", typeof(GetOneView));
            Routing.RegisterRoute("add", typeof(AddRestaurantView));

            Routing.RegisterRoute("staffs", typeof(GetStaffView));
            Routing.RegisterRoute("staff", typeof(GetDetailsStaffView));

            Routing.RegisterRoute("products", typeof(GetProductsView));
            Routing.RegisterRoute("product", typeof(GetProductDetail));

            Routing.RegisterRoute("orders", typeof(GetOrderView));
        }



        /// <summary>
        /// Gère l'événement de navigation avant qu'il ne se produise.
        /// Réinitialise la navigation vers la liste des restaurants si nécessaire.
        /// </summary>
        /// <param name="args">Les arguments de l'événement de navigation, contenant les détails sur la navigation en cours.</param>
        protected override void OnNavigating(ShellNavigatingEventArgs args)
        {
            base.OnNavigating(args);

            if (isResetting)
                return;
          
            if (args.Source == ShellNavigationSource.ShellSectionChanged
                && args.Target.Location.OriginalString.Contains("//restaurants"))
            {
                args.Cancel(); // Annule la navigation en cours
                isResetting = true;
                try
                {
                    Current.GoToAsync("//restaurants");
                }
                finally
                {
                    isResetting = false;
                }
            }
        }


    }
}