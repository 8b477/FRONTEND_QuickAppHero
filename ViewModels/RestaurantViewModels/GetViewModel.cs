using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.RestaurantDto;
using FRONTEND_QuickAppHero.Models.Repository;

namespace FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

public partial class GetViewModel : ObservableObject
{

    [ObservableProperty]
    private List<GetAllRestaurantsDto> _restaurants;

    private readonly RestaurantRepository _repository;


    public GetViewModel()
    {
        _repository = new RestaurantRepository();
    }





    [RelayCommand]
    public async Task GetAllRestaurantAsync()
    {
        try
        {

            Restaurants = await _repository.GetAllRestaurantsAsync();
        }
        catch (Exception ex)
        {

            System.Diagnostics.Debug.WriteLine($"Error loading restaurants: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task NavigateToAddReso()
    {
        await Shell.Current.GoToAsync("///addRestaurantPage");
    }


}
