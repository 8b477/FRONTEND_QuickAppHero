using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetRestaurantView : ContentPage
{
  private readonly GetRestaurantViewModel _vm;
  public GetRestaurantView(GetRestaurantViewModel vm)
  {
    InitializeComponent();
    _vm = vm;
    BindingContext = _vm;
  }
 
}