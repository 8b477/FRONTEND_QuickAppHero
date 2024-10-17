using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetOneView : ContentPage
{

    public GetOneView(RestaurantByIdDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}