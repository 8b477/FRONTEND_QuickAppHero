using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.ProductDtos;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;

using Mopups.Services;
using System.Collections.ObjectModel;


namespace FRONTEND_QuickAppHero.ViewModels;
[QueryProperty("RestaurantId", "id")]
public partial class GetProductsViewModel : ObservableObject
{
    private readonly ProductRepository _productRepository;

    private string _restaurantId;
    public string RestaurantId
    {
        get => _restaurantId;
        set
        {
            _restaurantId = value;
            LoadProductsCommand.Execute(null);
        }
    }

    [ObservableProperty]
    private ObservableCollection<ProductDto>? _products;

    [ObservableProperty]
    private bool _isLoading;


    public GetProductsViewModel()
    {
        _productRepository = new ProductRepository();
        Products = new ObservableCollection<ProductDto>();
        Task.Run(LoadProducts);
    }



    [RelayCommand]
    private async Task LoadProducts()
    {
        if (IsLoading) return;
            try
            {
                IsLoading = true;

                if (!int.TryParse(RestaurantId, out int idRestau))
                {
                    throw new ArgumentException("Failed to parse string RestaurantId in int idRestau");
                }

                var products = await _productRepository.GetAllProductsAsync(idRestau);

                Products?.Clear();

            if (products is null)
                throw new ArgumentNullException("Products","aucune infos à bind dans Products"); 

                foreach (var product in products)
                {
                    Products?.Add(product);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading restaurants: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
    }


    [RelayCommand]
    private async Task GetProductById(ProductDto product)
    {
        await Shell.Current.GoToAsync($"product?idRestau={RestaurantId}&id={product.ProductID}");
    }


    [RelayCommand]
    private async Task AddNewProductpopup()
    {
        bool conversion = int.TryParse(RestaurantId, out int idRestau);

        if (conversion)
        {
            var popup = new AddNewProductPopup(idRestau, _productRepository);
            await MopupService.Instance.PushAsync(popup);
        }
    }


}


