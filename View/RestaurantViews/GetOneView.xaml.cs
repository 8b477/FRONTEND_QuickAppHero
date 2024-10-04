using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

namespace FRONTEND_QuickAppHero.View.RestaurantViews;

public partial class GetOneView : ContentPage
{
    

    public GetOneView(RestaurantByIdDetailViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }



}