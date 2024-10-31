using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

namespace FRONTEND_QuickAppHero.ViewModels;

public partial class AddRestaurantViewModel : ObservableObject
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly RestaurantRepository _repository;
    private readonly IMessenger _messenger;
    public AddRestaurantViewModel(RestaurantRepository repository, IMessenger messenger)
    {
        _repository = repository;
        _messenger = messenger;
    }

    #endregion



    #region <-------------> VARIABLE <------------->

    [ObservableProperty]
    private string _newName = string.Empty;

    [ObservableProperty]
    private int _newTables_qnt;

    #endregion



    #region <-------------> CREATE <------------->

    [RelayCommand]
    private async Task AddRestaurant(RestaurantDto restau)
    {
        if (string.IsNullOrEmpty(NewName) || NewTables_qnt < 0)
        {
            await DialogService.DisplayAlert("Nom ou quantité de tables invalide",
                "Veuillez introduire une quantité de table supérieure ou égal à 0 et un nom de restaurant.", "OK");
        }

        if (NewTables_qnt == 0)
        {
            bool response = await DialogService.DisplayConfirmation("Nombre de tables est égal à zéro est correct ?",
                "Veuillez introduire une quantité de table superieure a 0 et un nom de restaurant.", "OK","Annuler");

            if (response) 
            {
                AddRestaurantDto dto = new()
                {
                    Name = NewName,
                    Tables_qnt = NewTables_qnt
                };

                await _repository.AddRestaurant(dto);
                await DialogService.DisplayAlert("Success", "Le restaurant a bien été enrengistré", "ok");
                _messenger.Send(new RestaurantAddedMessage());
                await Shell.Current.GoToAsync("..");
            }
        }
        return;
    }

    #endregion

}




