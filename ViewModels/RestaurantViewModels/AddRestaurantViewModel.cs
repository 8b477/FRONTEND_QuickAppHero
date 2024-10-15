using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO.RestaurantDto;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

namespace FRONTEND_QuickAppHero.ViewModels;

public partial class AddRestaurantViewModel : ObservableObject
{

    #region DI
    private readonly RestaurantRepository _repository;

    public AddRestaurantViewModel()
    {
        _repository = new RestaurantRepository();
    }
    #endregion



    #region Private Variables

    [ObservableProperty]
    private string _newName = string.Empty;

    [ObservableProperty]
    private int _newTables_qnt;

    #endregion



    #region AddMethod

    [RelayCommand]
    private async Task AddRestaurant()
    {
        if (string.IsNullOrEmpty(NewName) || NewTables_qnt <= 0)
        {
            DialogService.DisplayAlert("Nom ou quantit� de tables invalide",
                "Veuillez introduire une quantit� de table superieure a 0 et un nom de restaurant.", "OK");

        }

        AddRestaurantDto dto = new AddRestaurantDto
        {
            Name = NewName,
            Tables_qnt = NewTables_qnt
        };


        await _repository.AddRestaurant(dto);
        DialogService.DisplayAlert("Success", "Le restaurant as bien �t� enrengistr�", "ok");
        await Shell.Current.GoToAsync("restaurants");

    }

    #endregion


}




