using FRONTEND_QuickAppHero.Models.DTO;

using System.Diagnostics;
using System.Text;
using System.Text.Json;


namespace FRONTEND_QuickAppHero.Models.Repository;

public class LoginRepository
{
    #region DI
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;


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
    /// Permet de fake le SSL pour le debug dans un contexte ou l'API appeler est héberger en local et simule donc le SSL
    /// Le mobile est super strict et ne reconnais pas le SSL comme legit
    /// Cette méthode nous aide donc à résoudre à ce problème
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
    public async Task<string?> Login(LoginDto loginUser)
    {
        //Data to retrieve
        string? token = null;

        try
        {
            var json = JsonSerializer.Serialize(loginUser);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync("https://10.0.2.2:62725/api/Authentication", content);

            if (response.IsSuccessStatusCode)
            {
                string responseContent = await response.Content.ReadAsStringAsync();

                token = JsonSerializer.Deserialize<string>(responseContent,_serializerOptions);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"API error: {response.StatusCode}, {errorContent}");
                return null;
            }
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"HTTP Request Exception: {ex.Message}");
            Debug.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Unexpected error: {ex.Message}");
            return null;
        }

        return token;
    }
    #endregion
}
