using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mopups.Services;
using System.Collections.ObjectModel;
using FRONTEND_QuickAppHero.Services;
using CommunityToolkit.Mvvm.Messaging;



namespace FRONTEND_QuickAppHero.ViewModels;
[QueryProperty("RestaurantId", "id")]
public partial class ProductsViewModel : ObservableObject
{
    // <--------------------------------> TODO <-------------------------------->
    //
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly ProductRepository _productRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly IMessenger _messenger;
    private readonly TaskCompletionSource _initializationCompletionSource = new();
    public ProductsViewModel(
        ProductRepository productRepository,
        CategoryRepository categoryRepository,
        IMessenger messenger
        )
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _messenger = messenger;

        _messenger.Register<ProductAddedMessage>(this, async (r, m) =>
        {
            await LoadProducts();
        });

        _messenger.Register<ProductDeletedMessage>(this, async (r, m) =>
        {
            await LoadProducts();
        });

        _messenger.Register<ProductModifiedMessage>(this, async (r, m) =>
        {
            await LoadProducts();
        });
    }

    #endregion



    #region <-------------> VARIABLE <------------->

    public Task InitialazationTask { get; set;  }

    [ObservableProperty]
    private int _restaurantId;

    [ObservableProperty]
    private ObservableCollection<ProductDto>? _products;

    [ObservableProperty]
    private ObservableCollection<ProductDto>? _productsFiltered;

    [ObservableProperty]
    private ObservableCollection<string> _existingCategories;

    [ObservableProperty]
    private ObservableCollection<CategoryDto> _categories;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private ObservableCollection<char> _alphabetList;

    [ObservableProperty]
    private bool _isCategoriesVisible = false;

    [ObservableProperty]
    private bool _isAlphabetVisible = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(InfoSearchIsActived))]
    private string _valueCateSelected = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(InfoSearchIsActived))]
    private char _valueLetterSelected;

    [ObservableProperty]
    private bool _infoSearchIsActived = false;
    #endregion



    #region <-------------> LOAD <------------->

    partial void OnRestaurantIdChanged(int value)
    {
        if (value > 0 && !_initializationCompletionSource.Task.IsCompleted)
        {
            InitialazationTask = InitializeAsync();
        }
    }


    [RelayCommand]
    private async Task LoadProducts()
    {
        try
        {
            IsLoading = true;

            if (RestaurantId == 0)
            {
                throw new ArgumentException("Failed to parse string RestaurantId in int idRestau");
            }

            var products = await _productRepository.GetAllProductsAsync(RestaurantId);

            if(products is not null)
            {
                Products = new ObservableCollection<ProductDto>(products);
                ProductsFiltered = new ObservableCollection<ProductDto>(products.OrderBy(p => p.ProductName));

                InitializeAlphabet();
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


    private async Task LoadCategories()
    {
        try
        {
            var categories = await _categoryRepository.GetAllCategoriesAsync();

            if (Products is not null)
            {
                Categories = new ObservableCollection<CategoryDto>(categories);

                InitializeCategoriesFilter();
            }

        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading categories: {ex.Message}");
            throw;
        }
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
        var popup = new AddNewProductPopup(RestaurantId, _productRepository, Categories, _messenger);
        await MopupService.Instance.PushAsync(popup);
    }

    #endregion



    #region <-------------> FILTER <------------->

    private void ApplyFilters()
    {
        var query = Products?.AsEnumerable() ?? Enumerable.Empty<ProductDto>();

        // Category filter (unchanged since it's still a string)
        if (!string.IsNullOrWhiteSpace(ValueCateSelected))
        {
            query = query.Where(p =>
                p.Category.CategoryName.Equals(ValueCateSelected,
                StringComparison.OrdinalIgnoreCase));
        }

        // Letter filter (updated for char)
        if (ValueLetterSelected != default(char) && !char.IsWhiteSpace(ValueLetterSelected))
        {
            query = query.Where(x =>
                x.ProductName.StartsWith(ValueLetterSelected.ToString(),
                StringComparison.OrdinalIgnoreCase));
        }

        ProductsFiltered = new ObservableCollection<ProductDto>(query);
    }

    [RelayCommand]
    private async Task CategorySelected(string cateSelected)
    {
        if (cateSelected is null || Products is null) return;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            SoftResetSearch();
            ValueCateSelected = cateSelected;
            OnChoiceCategoryFilterSelectedChangeAlphabetFilter(cateSelected);
            ApplyFilters();
        });

        await ToggleCategoryVisibility();
    }

    [RelayCommand]
    private async Task AlphabetLetterSelected(char letterSelected)
    {
        if (char.IsWhiteSpace(letterSelected) || !char.IsLetterOrDigit(letterSelected) || Products is null) return;
        ValueLetterSelected = letterSelected;
        ApplyFilters();     
    }

    [RelayCommand]
    private async Task ResetSearch()
    {
        InitializeAlphabet();
        ValueCateSelected = "";
        ValueLetterSelected = default(char);
        ProductsFiltered = new ObservableCollection<ProductDto>(Products?.OrderBy(p => p.ProductName).ToList() ?? []);
    }

    #endregion



    #region <-------------> MANAGE NOTIFY PROPERTY CHANGE FOR <------------->

    partial void OnValueCateSelectedChanged(string value)
    {
        UpdateInfoSearchStatus();

        //if (!string.IsNullOrEmpty(value))
        //{
        //    MainThread.BeginInvokeOnMainThread(() =>
        //    {
        //        OnChoiceCategoryFilterSelectedChangeAlphabetFilter(value);
        //        OnPropertyChanged(nameof(AlphabetList));
        //    });
        //}
    }
    partial void OnValueLetterSelectedChanged(char value) => UpdateInfoSearchStatus();

    #endregion



    #region <-------------> TOOLS <------------->

    private void SoftResetSearch()
    {
        ValueLetterSelected = default(char);
    }

    private async Task InitializeAsync()
    {
        try
        {
            await LoadProducts();

            _ = LoadCategories().ConfigureAwait(false);

            _initializationCompletionSource.TrySetResult();
        }
        catch (Exception ex)
        {
            _initializationCompletionSource.SetException(ex);
            throw;
        }
    }


    private void InitializeCategoriesFilter()
    {
        var CategoriesName = Products?.Select(p => p.Category.CategoryName)
                                      .ToList()
                                      .Distinct();

        if (CategoriesName is null)
            throw new ArgumentNullException(nameof(CategoriesName));

        ExistingCategories = new ObservableCollection<string>(CategoriesName);
    }


    private void InitializeAlphabet()
    {
        var initializeCharArray = Products!
                                            .Select(p => p.ProductName[0])
                                            .Distinct()
                                            .OrderBy(c => c);

        AlphabetList = new ObservableCollection<Char>(initializeCharArray);
    }

    private void OnChoiceCategoryFilterSelectedChangeAlphabetFilter(string categoryName)
    {
        var filteredChars = Products!
                                            .Where(p => p.Category.CategoryName == categoryName)
                                            .Select(p => p.ProductName[0])
                                            .Distinct()
                                            .OrderBy(a => a)
                                            .ToList();

        MainThread.BeginInvokeOnMainThread(() =>
        {
            AlphabetList.Clear();
            foreach (var c in filteredChars)
            {
                AlphabetList.Add(c);
            }
            OnPropertyChanged(nameof(AlphabetList));
        });
    }



    // For the view
    public async Task WaitForInitialisation()
    {
        await _initializationCompletionSource.Task;
    }


    [RelayCommand]
    private async Task ToggleCategoryVisibility()
    {
        IsCategoriesVisible = !IsCategoriesVisible;
        IsAlphabetVisible = !IsAlphabetVisible;
    }


    private void UpdateInfoSearchStatus()
    {
        InfoSearchIsActived = !string.IsNullOrWhiteSpace(ValueCateSelected) ||
                              (ValueLetterSelected != default(char) && !char.IsWhiteSpace(ValueLetterSelected));
    }

    #endregion
}



