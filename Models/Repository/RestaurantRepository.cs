using FRONTEND_QuickAppHero.Models.DTO.RestaurantDto;
using System;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;



namespace FRONTEND_QuickAppHero.Models.Repository;

public class RestaurantRepository
{

    public List<GetAllRestaurantsDto> restaurants;
    public GetOneCompleteDto restaurantById;

    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;

    #region DI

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



    #region Get Methods

    #region GetAll

    public async Task<List<GetAllRestaurantsDto>> GetAllRestaurantsAsync()
    {
        try
        {
            // Get and send Token at httpRequestHeader
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
            //---------------------------------------------

            HttpResponseMessage response = await _httpClient.GetAsync("https://10.0.2.2:7187/api/Restaurant" );
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                restaurants = JsonSerializer.Deserialize<List<GetAllRestaurantsDto>>(content, _serializerOptions);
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
    #endregion


    #region GetById


    public async Task<GetOneCompleteDto> GetById(int id)
    {
        try
        {
            // Get and send Token at httpRequestHeader
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
            //---------------------------------------------

            HttpResponseMessage response = await _httpClient.GetAsync("https://10.0.2.2:7187/api/Restaurant/getById/" + id);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                restaurantById = JsonSerializer.Deserialize<GetOneCompleteDto>(content, _serializerOptions);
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


    #endregion


    #region Add

    public async Task AddRestaurant(AddRestaurantDto dto)
    {

        try
        {
            // Get and send Token at httpRequestHeader
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        //---------------------------------------------
            JsonContent jsonContent = JsonContent.Create(dto);
            HttpResponseMessage response = await _httpClient.PostAsync("https://10.0.2.2:7187/api/Restaurant", jsonContent);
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
        

    }


    #endregion


    #region Edit Method


    public async Task EditRestaurant(EditRestaurantDto dto, int id)
    {
        try
        {
            // Get and send Token at httpRequestHeader
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
            //---------------------------------------------
            JsonContent jsonContent = JsonContent.Create(dto);
            HttpResponseMessage response = await _httpClient.PatchAsync($"https://10.0.2.2:7187/api/Restaurant/{id}", jsonContent);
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
    }


    #endregion

}
