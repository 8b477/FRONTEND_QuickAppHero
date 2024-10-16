using FRONTEND_QuickAppHero.Models.DTO.OwnerDtos;

using System.Diagnostics;
using System.Text.Json;


namespace FRONTEND_QuickAppHero.Models.Repository
{
    public class OwnerRepository
    {
        // <--------------------------------> TODO <-------------------------------->
        // 
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _serializerOptions;

        public OwnerRepository()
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

        public List<GetAllOwnerDto>? ownerList;

        #endregion



        #region <-------------> CREATE <------------->

        #endregion



        #region <-------------> GET <------------->

        public async Task<List<GetAllOwnerDto>?> GetAllOwnerAsync()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync("https://10.0.2.2:7187/api/Owner");
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    ownerList = JsonSerializer.Deserialize<List<GetAllOwnerDto>?>(content, _serializerOptions);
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
            return ownerList;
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
}
