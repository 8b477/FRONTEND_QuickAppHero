using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FRONTEND_QuickAppHero.Models.DTO;


namespace FRONTEND_QuickAppHero.Models.Repository;

public class LoginRepository
{
    #region DI
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;
    public TokenModel Token { get; private set; }

    public LoginRepository()
    {
#if DEBUG
        HttpClientHandler insecureHandler = GetSSLForDebugMod();
        _httpClient = new HttpClient(insecureHandler);
#else
            _client = new HttpClient();
#endif
        _serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }
    #endregion



    #region Private methods
    /// <summary>
    /// Permet de fake le SSL pour le debug dans un contexte ou l'API appeler est h�berger en local et simule donc le SSL
    /// Le mobile est super strict et ne reconnais pas le SSL comme legit
    /// Cette m�thode nous aide donc � r�soudre � ce probl�me
    /// </summary>
    /// <returns>Retourne un fake certificat SSL</returns>
    private HttpClientHandler GetSSLForDebugMod()
    {
        HttpClientHandler handler = new();
        handler.ServerCertificateCustomValidationCallback = (message, certificat, chain, error) =>
        {
            return true;
        };
        return handler;
    }
    #endregion


    #region Retrieve datas from API
    /// <summary>
    /// Tente de connecter l'utilisateur en envoyant ses informations d'authentification à une API.
    /// Sérialise les données de `loginUser` en JSON et envoie une requête POST à l'API d'authentification.
    /// Si la requête réussit, la réponse est désérialisée en un objet `TokenModel`.
    /// 
    /// En cas d'erreur, capture et log les exceptions suivantes :
    /// - <see cref="HttpRequestException"/> : En cas d'échec de la requête HTTP, un message d'erreur est enregistré.
    ///   Si une exception interne est présente, son message est également logué.
    /// - Autres exceptions : Toutes les autres erreurs imprévues sont capturées et loguées.
    /// 
    /// Cette méthode est principalement utilisée lors du développement local où l'API est hébergée en local.
    /// </summary>
    /// <param name="loginUser">Objet `LoginDto` contenant les informations de connexion de l'utilisateur.</param>
    /// <returns>Retourne un objet `TokenModel` si la connexion est réussie, sinon `null` en cas d'échec.</returns>
    /// 
    public async Task<TokenModel?> Login(LoginDto loginUser)
    {
        try
        {
            JsonContent jsonContent = JsonContent.Create(loginUser);
            HttpResponseMessage response = await _httpClient.PostAsync("https://10.0.2.2:7187/api/Authentication", jsonContent);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                Token = JsonSerializer.Deserialize<TokenModel>(content, _serializerOptions);
            }
        }
        catch (Exception ex)
        {
            // bool error = ex is HttpRequestException && ex.InnerException != null;
            if (ex is HttpRequestException _errorHttp)
            {
                Debug.WriteLine($"HTTP Request Exception: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
            }
            else
            {
                Debug.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
        return Token;
    }

    #endregion

    #region Name
    
    #endregion
}
