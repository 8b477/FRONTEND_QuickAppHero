using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;


namespace FRONTEND_QuickAppHero.View.RestaurantViews;

public partial class AddView : ContentPage
{
	public AddView()
	{
		InitializeComponent();

        BindingContext = new AddViewModel();

        if (BindingContext is AddViewModel viewModel)
        {
            
        }
    }
}