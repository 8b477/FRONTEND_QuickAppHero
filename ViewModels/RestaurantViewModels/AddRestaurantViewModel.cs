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
    private int _newTables_qnt = 1;

    #endregion



    #region <-------------> CREATE <------------->

    [RelayCommand]
    private async Task AddRestaurant(RestaurantDto restau)
    {
        if (string.IsNullOrEmpty(NewName))
        {
            await DialogService.DisplayAlert("Erreur",
                "Le nom du restaurant est obligatoire.", "OK");
            return;
        }

        if (NewTables_qnt <= 0)
        {
            await DialogService.DisplayAlert("Erreur",
                "Veuillez introduire une quantité de table supérieure ou égal à 1.", "OK");
            return;
        }

        if (NewTables_qnt == 1)
        {
            bool response = await DialogService.DisplayConfirmation("Attention",
                "Nombre de table est '1', voulez-vous continuer ?", "Oui","Non");

            if (response) 
            {
                AddRestaurantDto dto = new()
                {
                    Name = NewName,
                    Tables_qnt = NewTables_qnt
                };

                var responseAPI = await _repository.AddRestaurant(dto);

                if (responseAPI != null)
                {
                    await DialogService.DisplayAlert("Success", "Le restaurant a bien été enrengistré", "Ok");
                    _messenger.Send(new RestaurantAddedMessage());
                    await Shell.Current.GoToAsync("..");
                    return;
                }
            }
        }
        await DialogService.DisplayAlert("Erreur", "Un problème est survenus, vérifier les champs à remplir", "ok");
        return;
    }

    #endregion

}




