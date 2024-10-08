using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;


namespace FRONTEND_QuickAppHero.View.RestaurantViews;

public partial class AddRestaurantView : ContentPage
{
	public AddRestaurantView()
	{
		InitializeComponent();

        BindingContext = new AddRestaurantViewModel();

        if (BindingContext is AddRestaurantViewModel viewModel)
        {
            
        }
    }
}