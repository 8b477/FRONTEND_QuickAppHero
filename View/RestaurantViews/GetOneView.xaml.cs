using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetOneView : ContentPage
{
    private readonly RestaurantByIdDetailViewModel _vm;
    public GetOneView(RestaurantByIdDetailViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
}