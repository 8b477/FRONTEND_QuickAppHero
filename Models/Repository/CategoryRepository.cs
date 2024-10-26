using FRONTEND_QuickAppHero.Models.DTO;

using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;

namespace FRONTEND_QuickAppHero.Models.Repository;

public class CategoryRepository
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;

    public CategoryRepository()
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

    public CategoryDto Category = new();
    public List<CategoryDto> Categories = [];

    #endregion



    #region <-------------> CREATE <------------->

    #endregion



    #region <-------------> GET <------------->

    public async Task<List<CategoryDto>> GetAllCategoriesAsync()
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync($"https://10.0.2.2:7187/api/Category");
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                Categories = JsonSerializer.Deserialize<List<CategoryDto>>(content, _serializerOptions)!;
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
        return Categories;
    }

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
