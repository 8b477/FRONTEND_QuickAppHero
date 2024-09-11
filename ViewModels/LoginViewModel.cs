using System.Net.Http.Json;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

namespace FRONTEND_QuickAppHero.ViewModels;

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
		// LoginDto identifiant = new(Mail, Mdp);
        LoginDto identifiant = new(Mail,Mdp);

		// string? responseAPI = await _loginService.Login(identifiant);
		TokenModel? responseAPI = await _loginService.Login(identifiant);

        if (responseAPI is null)
        {
            await _dialogService.DisplayAlert("Erreur de connexion",
                            "�chec de la connexion. Veuillez v�rifier vos identifiants.", "OK");
        }
        else
        {
            Token = responseAPI.Token;
            await _dialogService.DisplayAlert("Succ�s",
                "Connexion r�ussie !", "OK");
        }
    }
    
    #endregion


}