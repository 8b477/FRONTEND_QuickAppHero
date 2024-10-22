using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mopups.Services;
using System.Collections.ObjectModel;


namespace FRONTEND_QuickAppHero.ViewModels;
[QueryProperty("RestaurantId", "id")]
public partial class ProductsViewModel : ObservableObject
{
    // <--------------------------------> TODO <-------------------------------->
    // NAVIGATION :
    // -> Fix the back arrow, when navigating by action modified or delete may
    //    be more, test full path and fix this (absolute path is needed 'i think')
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly ProductRepository _productRepository;
    public ProductsViewModel(ProductRepository productRepository)
    {
        _productRepository = productRepository;
        Products = new ObservableCollection<ProductDto>();
        Task.Run(LoadProducts);
        InitializeAlphabet();
    }

    #endregion



    #region <-------------> VARIABLE <------------->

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

    [ObservableProperty]
    private ObservableCollection<string> _alphabetList;

    [ObservableProperty]
    private bool _isCategoriesVisible = false;

    [ObservableProperty]
    private bool _isAlphabetVisible = true;
    #endregion



    #region <-------------> LOAD <------------->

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
                throw new ArgumentNullException("Products", "aucune infos à bind dans Products");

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

    private void InitializeAlphabet()
    {
        AlphabetList = new ObservableCollection<string>(
            Enumerable.Range('A', 26).Select(c => ((char)c).ToString())
        );
    }

    #endregion



    #region <-------------> NAVIGATION <------------->

    [RelayCommand]
    private async Task GetProductById(ProductDto product)
    {
        await Shell.Current.GoToAsync($"product?idRestau={RestaurantId}&id={product.ProductID}");
    }

    #endregion



    #region <-------------> CREATE <------------->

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

    #endregion



    #region <-------------> TOOLS <------------->
    [RelayCommand]
    private async Task ToggleCategoryVisibility()
    {
        IsCategoriesVisible = !IsCategoriesVisible;
        IsAlphabetVisible = !IsAlphabetVisible;
    }
    #endregion
}


