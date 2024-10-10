using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetRestaurantView : ContentPage
{

    private GetRestaurantViewModel _viewModel;
    public GetRestaurantView()
	{
		InitializeComponent();
        _viewModel = new GetRestaurantViewModel();

		BindingContext = _viewModel;
    }


    // public async void ApplyQueryAttributes(IDictionary<string, object> query)
    // {
    //     if (query.ContainsKey("reload") && (bool)query["reload"])
    //     {
    //         await _viewModel.GetAllRestaurantAsync();
    //     }
    // }

    // protected override 
    // protected override async Task<bool> OnBackButtonPressed()
    // {
    //     await Shell.Current.GoToAsync("..");
    //     return true;
    // }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.GetAllRestaurantAsync();
    }


}