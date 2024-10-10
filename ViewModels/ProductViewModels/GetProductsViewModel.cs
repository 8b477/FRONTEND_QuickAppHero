using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FRONTEND_QuickAppHero.ViewModels;
[QueryProperty(nameof(RestaurantId), "id")]
public partial class GetProductsViewModel : ObservableObject
{
    [ObservableProperty]
    private int _restaurantId;
    // public int RestaurantId
    // {
    //     get => _restaurantId;
    //     set
    //     {
    //         _restaurantId = value;
    //         // LoadRestaurantCommand.Execute(null);
    //     }
    // }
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
// [QueryProperty("RestaurantId", "id")]
// public partial class RestaurantByIdDetailViewModel : ObservableObject
// {
//     private readonly RestaurantRepository _repository;

//     public RestaurantByIdDetailViewModel(RestaurantRepository repo)
//     {
//         _repository = repo;
//     }

//     [ObservableProperty]
//     private GetOneCompleteDto _restaurant;

//     private int _restaurantId;
//     public int RestaurantId
//     {
//         get => _restaurantId;
//         set
//         {
//             _restaurantId = value;
//             LoadRestaurantCommand.Execute(null);
//         }
//     }


//     [RelayCommand]
//     private async Task LoadRestaurant()
//     {
//         Restaurant = await _repository.GetById(RestaurantId);
//     }

//     [RelayCommand]
//     private async Task NavigateToHome()
//     {
//         await Shell.Current.GoToAsync("///GetView");
//     }

// }