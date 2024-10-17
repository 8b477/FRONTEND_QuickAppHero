using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.RestaurantDto;
using FRONTEND_QuickAppHero.Models.Repository;

namespace FRONTEND_QuickAppHero.ViewModels;
public partial class GetRestaurantViewModel : ObservableObject
{

    #region Private Variables

    [ObservableProperty]
    private ObservableCollection<GetAllRestaurantsDto> _restaurants;
    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _dialogIsOpen = false;

    [ObservableProperty]
    private bool _restaurantId;

    #endregion


    #region DI
    private readonly RestaurantRepository _repository;


    public GetRestaurantViewModel()
    {
        _repository = new RestaurantRepository();
        Restaurants = new ObservableCollection<GetAllRestaurantsDto>();
        // Chargement initial des données
        Task.Run(LoadRestaurantsAsync);
    }

    #endregion


    #region GetAllMethod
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

    #endregion


    #region GetByIdMethod
    [RelayCommand]
    public async Task GetRestoById(GetAllRestaurantsDto dto)
    {
        if (dto != null)
        {
            try
            {
                var navigationParameter = new Dictionary<string, object>
            {
                { "id", dto.Id }
            };
                await Shell.Current.GoToAsync("restaurant", navigationParameter);
            }
            catch (Exception ex)
            {
                // Log the exception or show an error message
                Console.WriteLine($"Navigation error: {ex.Message}");
            }
        }
        else
        {
            // Handle the case where dto is null
            Console.WriteLine("GetRestoById was called with a null dto");
        }
    }
    #endregion

    #region Navigation Methods
    [RelayCommand]
    private async Task NavigateToAddResto()
    {
        await Shell.Current.GoToAsync($"add");
    }
    #endregion
}
