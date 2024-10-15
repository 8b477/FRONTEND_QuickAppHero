using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetRestaurantView : ContentPage
{
  public GetRestaurantView()
  {
    InitializeComponent();
    BindingContext = new GetRestaurantViewModel();
  }
 
}