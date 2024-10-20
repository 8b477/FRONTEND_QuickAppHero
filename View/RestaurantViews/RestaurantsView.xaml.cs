using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class RestaurantsView : ContentPage
{
  private readonly RestaurantsViewModel _vm;
  public RestaurantsView(RestaurantsViewModel vm)
  {
    InitializeComponent();
    _vm = vm;
    BindingContext = _vm;
  }
 
}