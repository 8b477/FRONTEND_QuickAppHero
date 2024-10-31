using FRONTEND_QuickAppHero.Models.DTO;

using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace FRONTEND_QuickAppHero.Models.Repository;

public class StaffRepository
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;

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

    #endregion



    #region <-------------> VARIABLE <------------->

    public List<StaffDto>? staffs;
    public StaffDto? staff;
    public StaffDto? upStaff;

    #endregion



    #region <-------------> CREATE <------------->

    public async Task<bool> AddStaff(CreateStaffDto createStaffDto)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var wazzaaaa = new
            {
                idRestau = createStaffDto.IdRestau,
                name = createStaffDto.Name,
                role = (int?)createStaffDto.Role,
                startDate = createStaffDto.StartDate
            };

            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("https://10.0.2.2:7187/api/Staff", wazzaaaa);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
    #endregion



    #region <-------------> GET <------------->

    public async Task<List<StaffDto>?> GetAllStaffAsync(int restaurantId)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync("https://10.0.2.2:7187/api/Staff/Restaurant/" + restaurantId);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                staffs = JsonSerializer.Deserialize<List<StaffDto>?>(content, _serializerOptions);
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


    public async Task<StaffDto?> GetById(int id)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync($"https://10.0.2.2:7187/api/Staff/getById/{id}");

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                staff = JsonSerializer.Deserialize<StaffDto>(content, _serializerOptions)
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



    #region <-------------> UPDATE <------------->

    public async Task<StaffDto?> Edit(int id, UpdateStaffDto staff)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var editStaffDTO = new
            {
                name = staff.Name,
                role = (int)staff.Role,
                restaurant_ID = staff.RestaurantId
            };

            var response = await _httpClient.PutAsJsonAsync($"https://10.0.2.2:7187/api/Staff/{id}", editStaffDTO);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<StaffDto>(content, _serializerOptions);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Error: {response.StatusCode}, {errorContent}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            throw;
        }
    }

    #endregion



    #region <-------------> DELETE <------------->

    public async Task<bool> Delete(int id)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);


            var response = await _httpClient.DeleteAsync($"https://10.0.2.2:7187/api/Staff/{id}");

            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            throw;
        }
    }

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


