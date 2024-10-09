using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

namespace FRONTEND_QuickAppHero.View.RestaurantViews;

public partial class GetRestaurantView : ContentPage
{
    public GetRestaurantView()
    {
        InitializeComponent();
        BindingContext = new GetRestaurantViewModel();
    }
}