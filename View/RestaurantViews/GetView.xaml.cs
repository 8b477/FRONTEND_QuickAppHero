using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

namespace FRONTEND_QuickAppHero.View.RestaurantViews;

public partial class GetView : ContentPage
{
	public GetView()
	{
		InitializeComponent();

		BindingContext = new GetViewModel();

        if (BindingContext is GetViewModel viewModel)
        {
            viewModel.GetAllRestaurantAsync();
        }
    }
}