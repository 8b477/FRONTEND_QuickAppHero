using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetOneView : ContentPage
{
    private readonly RestaurantByIdDetailViewModel _vm;
    public GetOneView()
    {
        InitializeComponent();
        _vm = new RestaurantByIdDetailViewModel();
        BindingContext = _vm;
    }
    // public async void ApplyQueryAttributes(IDictionary<string, object> query)
    // {
    //     if (query.ContainsKey("reload") && (bool)query["reload"])
    //     {
    //         await _vm.;
    //     }
    // }
}