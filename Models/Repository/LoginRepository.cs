using FRONTEND_QuickAppHero.Models.DTO;

using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;


namespace FRONTEND_QuickAppHero.Models.Repository;

public class LoginRepository
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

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



    #region <-------------> VARIABLE <------------->

    public TokenModel? Token { get; private set; }

    #endregion



    #region <-------------> CREATE <------------->

    public async Task<TokenModel?> Login(LoginDto loginUser)
    {
        try
        {
            JsonContent jsonContent = JsonContent.Create(loginUser);
            HttpResponseMessage response = _httpClient.PostAsync("https://10.0.2.2:7187/api/Authentication", jsonContent).Result;
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                Token = JsonSerializer.Deserialize<TokenModel>(content, _serializerOptions);
            }
        }
        catch (Exception ex)
        {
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



    #region <-------------> GET <------------->



    #endregion



    #region <-------------> UPDATE <------------->

    #endregion



    #region <-------------> DELETE <------------->

    #endregion



    #region <-------------> TOOLS <------------->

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

}
