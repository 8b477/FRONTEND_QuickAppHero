using FRONTEND_QuickAppHero.Models.DTO.StaffDtos;

using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;

namespace FRONTEND_QuickAppHero.Models.Repository;

public class StaffRepository
{

    public List<GetStaffDto> staffs;
    public GetStaffDto? staff;

    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;


    #region DI
    public StaffRepository()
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


    #region Get Region


    public async Task<List<GetStaffDto>> GetAllStaffAsync(int restaurantId)
    {
        try
        {
            // Get and send Token at httpRequestHeader
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
            //---------------------------------------------

            HttpResponseMessage response = await _httpClient.GetAsync("https://10.0.2.2:7187/api/Staff/Restaurant/" + restaurantId);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                staffs = JsonSerializer.Deserialize<List<GetStaffDto>>(content, _serializerOptions);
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
        return staffs;
    }


    public async Task<GetStaffDto?> GetById(int id)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync($"https://10.0.2.2:7187/api/Staff/getById/{id}");

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                staff = JsonSerializer.Deserialize<GetStaffDto>(content, _serializerOptions)
                        ??
                        throw new ArgumentNullException("JsonSerializer.Deserialize<GetStaffDto>", "La valeur de retour est null");

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
        return staff;
    }

    #endregion

}
