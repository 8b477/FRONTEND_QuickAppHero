using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

namespace FRONTEND_QuickAppHero.ViewModels.LoginViewModel;

public partial class LoginViewModel : ObservableObject
{
    #region DI
    private readonly LoginRepository _loginService;
    private readonly DialogService _dialogService;
    public LoginViewModel()
    {
        _loginService = new LoginRepository();
        _dialogService = new DialogService();
    }
    #endregion



    #region Variables (observable)
    [ObservableProperty]
    private string _mail = "michel@mail.be";

    [ObservableProperty]
    private string _mdp = "Test1234*";

    [ObservableProperty]
    private string _token = "";
    #endregion

    #region Command methods (event)
    [RelayCommand]
    private async Task LoginMethod()
    {
        LoginDto identifiant = new(Mail, Mdp);

        TokenModel? responseAPI = await _loginService.Login(identifiant);

        if (!string.IsNullOrEmpty(responseAPI?.Token))
        {
            await SecureStorage.SetAsync("token", responseAPI?.Token);
        }

        if (responseAPI is null)
        {
            await _dialogService.DisplayAlert("Erreur de connexion",
                            "échec de la connexion. Veuillez vérifier vos identifiants.", "OK");
            return;
        }
        else
        {
            Token = await SecureStorage.GetAsync("token");
            await _dialogService.DisplayAlert("Success",
                "Connexion réussie !", "OK");
            await Shell.Current.GoToAsync("///getAllRestaurantsPage");
            return;
        }
    }

    #endregion


}