using FRONTEND_QuickAppHero.Models.DTO;

using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace FRONTEND_QuickAppHero.Models.Repository;

public class OrderRepository
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;


    public OrderRepository()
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

    List<OrderDto>? orders = [];
    OrderDto? order = new();

    #endregion



    #region <-------------> CREATE <------------->

    public async Task<bool> AddOrder(AddOrderDto order, int idRestau)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var json = JsonSerializer.Serialize(order);

            HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"https://10.0.2.2:7187/api/Order/{idRestau}", order);
            string responseBody = await response.Content.ReadAsStringAsync();

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            if (ex is HttpRequestException _errorHttp)
            {
                Debug.WriteLine($"HTTP Request Exception: {_errorHttp.Message}");
                if (_errorHttp.InnerException != null)
                {
                    Debug.WriteLine($"Inner Exception: {_errorHttp.InnerException.Message}");
                }
            }
            else
            {
                Debug.WriteLine($"Unexpected error: {ex.Message}");
            }
            return false;
        }
    }

    #endregion



    #region <-------------> GET <------------->

    public async Task<List<OrderDto>?> GetAllOrdersAsync(int idRestau)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync($"https://10.0.2.2:7187/api/Order/Restaurant/{idRestau}");
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                orders = JsonSerializer.Deserialize<List<OrderDto>?>(content, _serializerOptions);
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
        return orders;
    }


    public async Task<OrderDto?> GetOrderByIdAsync(int idOrder)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync($"https://10.0.2.2:7187/api/Order/{idOrder}");
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                order = JsonSerializer.Deserialize<OrderDto?>(content, _serializerOptions);
            }
        }
        catch (Exception ex)
        {
            if (ex is HttpRequestException _errorHttp)
            {
                Debug.WriteLine($"HTTP Request Exception: {_errorHttp.Message}");
                if (_errorHttp.InnerException != null)
                {
                    Debug.WriteLine($"Inner Exception: {_errorHttp.InnerException.Message}");
                }
            }
            else
            {
                Debug.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
        return order;
    }

    #endregion



    #region <-------------> UPDATE <------------->

    public async Task EditOrder(UpOrderDto order, int id)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.PatchAsJsonAsync($"https://10.0.2.2:7187/api/Order/{id}", order);
        }
        catch (Exception ex)
        {
            if (ex is HttpRequestException _errorHttp)
            {
                Debug.WriteLine($"HTTP Request Exception: {_errorHttp.Message}");
                if (_errorHttp.InnerException != null)
                {
                    Debug.WriteLine($"Inner Exception: {_errorHttp.InnerException.Message}");
                }
            }
            else
            {
                Debug.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }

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
