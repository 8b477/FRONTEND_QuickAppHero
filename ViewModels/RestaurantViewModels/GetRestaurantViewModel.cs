using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO.RestaurantDto;
using FRONTEND_QuickAppHero.Models.Repository;

using System.Collections.ObjectModel;

namespace FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels;

public partial class GetRestaurantViewModel : ObservableObject
{
    #region Private Variables
    [ObservableProperty]
    private ObservableCollection<GetAllRestaurantsDto> _restaurants;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _dialogIsOpen = false;
    #endregion

    #region DI
    private readonly RestaurantRepository _repository;
    #endregion

    public GetRestaurantViewModel()
    {
        _repository = new RestaurantRepository();
        Restaurants = new ObservableCollection<GetAllRestaurantsDto>();
        // Chargement initial des données
        Task.Run(LoadRestaurantsAsync);
    }

    [RelayCommand]
    private async Task LoadRestaurantsAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            var restaurants = await _repository.GetAllRestaurantsAsync();
            Restaurants.Clear();
            foreach (var restaurant in restaurants)
            {
                Restaurants.Add(restaurant);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading restaurants: {ex.Message}");
            // Vous pourriez ajouter ici une logique pour afficher une erreur à l'utilisateur
        }
        finally
        {
            IsLoading = false;
        }
    }

    #region GetByIdMethod
    [RelayCommand]
    public async Task GetRestoById(GetAllRestaurantsDto dto)
    {
        await Shell.Current.GoToAsync($"restaurant/detail?id={dto.Id}");
    }
    #endregion

    #region Navigation Methods
    [RelayCommand]
    private async Task NavigateToAddResto()
    {
        await Shell.Current.GoToAsync($"restaurant/add");
    }
    #endregion
}