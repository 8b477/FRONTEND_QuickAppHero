using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

namespace FRONTEND_QuickAppHero.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly LoginRepository _loginService;
    public ColumnDefinitionCollection GridColumns => GridHelpers.LoginGridDisplay(isWide);

    public LoginViewModel(LoginRepository loginService)
    {
        _loginService = loginService;
    }

    #endregion



    #region <-------------> VARIABLE <------------->

    public bool isWide => ScreenWidth > 600;

    [ObservableProperty]
    private string _mail = "michel@mail.be";

    [ObservableProperty]
    private string _mdp = "Test1234*";

    [ObservableProperty]
    private string _token;

    [ObservableProperty]
    private double _screenWidth;

    #endregion



    #region <-------------> LOGIN <------------->

    [RelayCommand]
    private async Task LoginMethod()
    {
        LoginDto identifiant = new(Mail, Mdp);

        TokenModel? responseAPI = await _loginService.Login(identifiant);

        if (responseAPI is null)
        {
            DialogService.DisplayAlert("erreur interne", "oups une erreure interne s'est produite veuillez réitérer votre requête", "OK");
        }

        if (!string.IsNullOrEmpty(responseAPI?.Token))
        {
            await SecureStorage.SetAsync("token", responseAPI.Token);
        }

        if (responseAPI is null)
        {
            DialogService.DisplayAlert("Erreur de connexion",
                            "échec de la connexion. Veuillez vérifier vos identifiants.", "OK");
            return;
        }
        else
        {
            Token = await SecureStorage.GetAsync("token") ?? throw new ArgumentNullException("SecureStorage.GetAsync(\"token\")", "The get value is null");

            if (Application.Current == null)
                throw new ArgumentNullException("Application.Current", "Can implement this element because is null");

            Application.Current.MainPage = new AppShell();
            return;
        }
    }

    #endregion



    #region <-------------> TOOLS <------------->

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