using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;

using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;


namespace FRONTEND_QuickAppHero.Models.Repository;

public class RestaurantRepository
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;


    public RestaurantRepository()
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

    public List<RestaurantDto>? restaurants;
    public RestaurantDto? restaurantById;

    #endregion



    #region <-------------> CREATE <------------->

    public async Task<RestaurantDto?> AddRestaurant(AddRestaurantDto dto)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("https://10.0.2.2:7187/api/Restaurant", dto);

            // Read error details if status code is not successful
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
            }

            return await response.Content.ReadFromJsonAsync<RestaurantDto>(_serializerOptions);
        }
        catch (Exception ex)
        {
            if (ex is HttpRequestException httpEx)
            {
                Debug.WriteLine($"HTTP Request Exception: {httpEx.Message}");
                Debug.WriteLine($"Status Code: {httpEx.StatusCode}");

                if (httpEx.InnerException != null)
                {
                    Debug.WriteLine($"Inner Exception: {httpEx.InnerException.Message}");
                    Debug.WriteLine($"Stack Trace: {httpEx.InnerException.StackTrace}");
                }
            }
            else
            {
                Debug.WriteLine($"Unexpected error type: {ex.GetType().Name}");
                Debug.WriteLine($"Message: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            // You might want to throw the exception instead of returning null
            // throw;
            return null;
        }
    }

    #endregion



    #region <-------------> GET <------------->

    public async Task<List<RestaurantDto>?> GetAllRestaurantsAsync()
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync("https://10.0.2.2:7187/api/Restaurant");
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                restaurants = JsonSerializer.Deserialize<List<RestaurantDto>?>(content, _serializerOptions);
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
        return restaurants;
    }


    public async Task<RestaurantDto?> GetById(int id)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync("https://10.0.2.2:7187/api/Restaurant/getById/" + id);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                restaurantById = JsonSerializer.Deserialize<RestaurantDto?>(content, _serializerOptions);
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
        return restaurantById;
    }

    #endregion



    #region <-------------> UPDATE <------------->

    public async Task EditRestaurant(EditRestaurantDto dto, int id)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            JsonContent jsonContent = JsonContent.Create(dto);
            HttpResponseMessage response = await _httpClient.PatchAsync($"https://10.0.2.2:7187/api/Restaurant/{id}", jsonContent);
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
    }

    public async Task EdtTablesQuantity(EditTablesQntDto dto, int id)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            JsonContent jsonContent = JsonContent.Create(dto);
            HttpResponseMessage response = await _httpClient.PatchAsync($"https://10.0.2.2:7187/api/Restaurant/editTables/{id}", jsonContent);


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
    }

    #endregion



    public async Task<bool> DeleteRestau(int idRestau)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.DeleteAsync($"https://10.0.2.2:7187/api/Restaurant/{idRestau}");

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
    }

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
