using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;

namespace FRONTEND_QuickAppHero.ViewModels;
public partial class GetRestaurantViewModel : ObservableObject
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly RestaurantRepository _repository;
    public GetRestaurantViewModel(RestaurantRepository repository)
    {
        _repository = repository;
        Restaurants = [];
        Task.Run(LoadRestaurantsAsync);
    }

    #endregion



    #region <-------------> VARIABLE <------------->

    [ObservableProperty]
    private ObservableCollection<RestaurantDto> _restaurants;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _dialogIsOpen = false;

    [ObservableProperty]
    private bool _restaurantId;

    #endregion



    #region <-------------> LOAD <------------->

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
            Console.WriteLine($"Error loading restaurants: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    #endregion



    #region <-------------> GET <------------->

    [RelayCommand]
    public async Task GetRestoById(RestaurantDto dto)
    {
        if (dto != null)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { "id", dto.Id }
            };
            await Shell.Current.GoToAsync("restaurant", navigationParameter);
        }
    }

    #endregion



    #region <-------------> NAVIGATIONG <------------->

    [RelayCommand]
    private async Task NavigateToAddResto()
    {
        await Shell.Current.GoToAsync($"add");
    }

    #endregion

}
