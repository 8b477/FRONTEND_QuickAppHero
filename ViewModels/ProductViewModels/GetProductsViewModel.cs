using CommunityToolkit.Mvvm.ComponentModel;

namespace FRONTEND_QuickAppHero.ViewModels.ProductViewModels;
[QueryProperty(nameof(RestaurantId), "id")]
public partial class GetProductsViewModel : ObservableObject
{

    [ObservableProperty]
    private int _restaurantId;


    public GetProductsViewModel()
    {

    }

    // partial void OnRestaurantIdChanged(int value)
    // {
    //     throw new NotImplementedException();
    // }

    public async Task NavigateToProduct(int RestaurantId)
    {

    }
}
