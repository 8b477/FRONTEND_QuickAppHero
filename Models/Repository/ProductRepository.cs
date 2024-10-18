using FRONTEND_QuickAppHero.Models.DTO.ProductDtos;

using System.Net.Http.Headers;
using System.Net.Http.Json;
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

    public async Task<bool> AddProduct(AddProductDto createStaffDto)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("https://10.0.2.2:7187/api/Product", createStaffDto);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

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


    public async Task<ProductDto?> GetProductAsync(int idProduct)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync($"https://10.0.2.2:7187/api/Product/{idProduct}");
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                product = JsonSerializer.Deserialize<ProductDto?>(content, _serializerOptions);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        return product;
    }

    #endregion



    #region <-------------> UPDATE <------------->

    public async Task<bool> EditProduct(UpProductDto product)
    {
        try
        {
            var token = await SecureStorage.GetAsync("token");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var editProductfDTO = new
            {
                id = product.ProductID,
                name = product.ProductName,
                description = product.ProductDescription,
                price = product.ProductPrice,
                categoriesId = product.Categories.ToArray()
            };

            var response = await _httpClient.PutAsJsonAsync($"https://10.0.2.2:7187/api/Product", editProductfDTO);

            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                //throw new HttpRequestException($"Error: {response.StatusCode}, {errorContent}");
                return false;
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


            var response = await _httpClient.DeleteAsync($"https://10.0.2.2:7187/api/Product?id={id}");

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
