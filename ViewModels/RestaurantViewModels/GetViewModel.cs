using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.RestaurantDto;
using FRONTEND_QuickAppHero.Models.Repository;

namespace FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

public partial class GetViewModel : ObservableObject
{

    #region Private Variables

    [ObservableProperty]
    private List<GetAllRestaurantsDto> _restaurants;

    [ObservableProperty]
    private GetOneCompleteDto _restaurantById;

    [ObservableProperty]
    private int _currentId;

    #endregion


    #region DI


    private readonly RestaurantRepository _repository;


    public GetViewModel()
    {
        _repository = new RestaurantRepository();
    }

    #endregion


    #region GetAllMethod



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

    #endregion


    #region GetByIdMethod

    [RelayCommand]
    public async Task GetRestoById(int id)
    {
        CurrentId = id;
        try
        {


            var result = await _repository.GetById(id);
            await NavigateToSelectedResto();
        }
        catch (Exception ex)
        {

            System.Diagnostics.Debug.WriteLine($"Error loading restaurant: {ex.Message}");
        }

    }


    #endregion




    #region Data Load Methods



    public async  Task<GetOneCompleteDto> LoadRestaurant()
    {
        return RestaurantById;
    }



    #endregion

    #region Navigation Methods


    [RelayCommand]
    private async Task NavigateToAddResto()
    {
        await Shell.Current.GoToAsync("///AddResto");
    }


    [RelayCommand]
    private async Task NavigateToSelectedResto()
    {
        await Shell.Current.GoToAsync("///GetOneResto");
    }
    
    [RelayCommand]
    private async Task NavigateToHome()
    {
        await Shell.Current.GoToAsync("///GetView");
    }


    #endregion




}
