using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

namespace FRONTEND_QuickAppHero.View.RestaurantViews;

public partial class GetOneView : ContentPage, IQueryAttributable
{

    private GetViewModel _viewModel;

    public GetOneView()
	{
		InitializeComponent();

        _viewModel = new GetViewModel();
        BindingContext = _viewModel;
        _viewModel.LoadRestaurant();
    }


    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {

        await _viewModel.LoadRestaurant();
    }



    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadRestaurant() ;
    }



}