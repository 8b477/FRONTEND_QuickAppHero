using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class RestaurantDetailView : ContentPage
{
    private readonly RestaurantDetailViewModel _vm;
    public RestaurantDetailView(RestaurantDetailViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
}