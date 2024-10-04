using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;
using FRONTEND_QuickAppHero.View.RestaurantViews;

namespace FRONTEND_QuickAppHero.ViewModels.LoginViewModel;

public partial class LoginViewModel : ObservableObject
{

    // <--------------------------------> TODO <-------------------------------->
    // - INSIDE 'LoginMethod()' METHOD :
    //   -> Review the deep logic of 'When to switch the value on false'
    //   - ATM i bind the value on true but the token can be invalid after the delay time validity set up in 'GenerateToken()' in Back
    //     -> SecureStorage.SetAsync("isAuthenticate", "true")
    // <--------------------------------> **** <-------------------------------->

    #region DI
    private readonly LoginRepository _loginService;
    private readonly DialogService _dialogService;
    public ColumnDefinitionCollection GridColumns => GridHelpers.LoginGridDisplay(isWide);

    public LoginViewModel()
    {
        _loginService = new LoginRepository();
        _dialogService = new DialogService();
    }
    #endregion


    #region Variables (normal)
    public bool isWide => ScreenWidth > 600;
    #endregion

    #region Variables (observable)
    [ObservableProperty]
    private string _mail = "michel@mail.be";

    [ObservableProperty]
    private string _mdp = "Test1234*";

    [ObservableProperty]
    private string _token = "";

    [ObservableProperty]
    private double _screenWidth;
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

            Application.Current.MainPage = new AppShell();

            return;
        }
    }

    [RelayCommand]
    private void SetNewScreenWidth(double screenWidth)
    {
        ScreenWidth = screenWidth;
    }

    partial void OnScreenWidthChanged(double value)
    {
        OnPropertyChanged(nameof(GridColumns));
        OnPropertyChanged(nameof(isWide));
    }
    #endregion


}