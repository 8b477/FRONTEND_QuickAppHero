using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

namespace FRONTEND_QuickAppHero.View.RestaurantViews;

public partial class GetRestaurantView : ContentPage
{
    private GetRestaurantViewModel _viewModel;
    public GetRestaurantView()
    {
        InitializeComponent();

        _viewModel = new GetRestaurantViewModel();

        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        await _viewModel.GetAllRestaurantAsync();
    }
}