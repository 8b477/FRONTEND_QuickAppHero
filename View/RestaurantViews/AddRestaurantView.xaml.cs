using FRONTEND_QuickAppHero.ViewModels;


namespace FRONTEND_QuickAppHero.View;

public partial class AddRestaurantView : ContentPage
{
    private readonly AddRestaurantViewModel _vm;
    public AddRestaurantView(AddRestaurantViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
}