using FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

namespace FRONTEND_QuickAppHero.View.RestaurantViews;

public partial class GetView : ContentPage, IQueryAttributable
{

    private GetViewModel _viewModel;
    public GetView()
	{
		InitializeComponent();

        _viewModel = new GetViewModel();

		BindingContext = _viewModel;



    }


    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("reload") && (bool)query["reload"])
        {
            await _viewModel.GetAllRestaurantAsync();
        }
    }



    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.GetAllRestaurantAsync();
    }


}