using FRONTEND_QuickAppHero.Models.DTO.ProductDtos;

using System.Net.Http.Headers;
using System.Text.Json;

namespace FRONTEND_QuickAppHero.Models.Repository;

public class ProductRepository
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _serializerOptions;

    public ProductRepository()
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

    public List<ProductDto>? products { get; set; }
    public ProductDto? product { get; set; }


    #endregion



    #region <-------------> CREATE <------------->

    #endregion



    #region <-------------> GET <------------->

    public async Task<List<ProductDto>?> GetAllProductsAsync(int idRestau)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync($"https://10.0.2.2:7187/api/Product/Restaurant/{idRestau}");
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                products = JsonSerializer.Deserialize<List<ProductDto>?>(content, _serializerOptions);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        return products;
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
