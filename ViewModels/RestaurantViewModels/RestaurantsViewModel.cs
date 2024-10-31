using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;


namespace FRONTEND_QuickAppHero.ViewModels;
public partial class RestaurantsViewModel : ObservableObject
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly RestaurantRepository _repository;
    private readonly IMessenger _messenger;
    public RestaurantsViewModel(RestaurantRepository repository, IMessenger messenger)
    {
        _repository = repository;
        _messenger = messenger;
        Restaurants = [];
        Task.Run(LoadRestaurantsAsync);

        _messenger.Register<RestaurantAddedMessage>(this, async (r,m) =>
        {
            await LoadRestaurantsAsync();
        });

        _messenger.Register<RestaurantDeletedMessage>(this, async (r, m) =>
        {
            await LoadRestaurantsAsync();
        });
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


    #region <-------------> NAVIGATION <------------->

    [RelayCommand]
    private async Task NavigateToAddResto()
    {
        await Shell.Current.GoToAsync($"add");
    }


    [RelayCommand]
    public async Task NavigateToResto(RestaurantDto dto)
    {
        if (dto != null)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { "restaurantDto", dto }
            };
            await Shell.Current.GoToAsync("restaurant", navigationParameter);
        }
    }

    #endregion

}
