using FRONTEND_QuickAppHero.ViewModels;


namespace FRONTEND_QuickAppHero.View;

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