using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;


using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;
using Mopups.Services;


namespace FRONTEND_QuickAppHero.ViewModels;

[QueryProperty("IdRestau", "id")]
public partial class OrderViewModel : ObservableObject
{
    // <--------------------------------> TODO <-------------------------------->
    // -> Suggest to create new order wether the GetAllOrdersAsync() return null
    // -> Find the way for display the REAL number of table in List<int> TableNbr
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly OrderRepository _orderRepository;
    private readonly ProductRepository _productRepository;

    public OrderViewModel(OrderRepository orderRepository, ProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        Orders = new ();
        Products = new ();
        TableNbr = new ();
        Order = new ();
    }

    #endregion



    #region <-------------> VARIABLE <------------->

    private int _idRestau;
    public int IdRestau
    {
        get => _idRestau;
        set
        {
            _idRestau = value;
            LoadOrdersCommand.Execute(null);
        }
    }

    [ObservableProperty]
    private ObservableCollection<OrderDto> _orders;

    [ObservableProperty]
    private AddOrderDto _order;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private List<int> _tableNbr;

    [ObservableProperty]
    private List<ProductDto> _products;

    #endregion



    #region <-------------> LOAD <------------->

    [RelayCommand]
    private async Task LoadOrdersAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            var orders = await _orderRepository.GetAllOrdersAsync(IdRestau);
            Orders?.Clear();
            foreach (var order in orders)
            {
                Orders?.Add(order);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading restaurants: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }


    [RelayCommand]
    private async Task LoadProductsAsync()
    {
        TableNbr = Enumerable.Range(1, 10).ToList(); // ----> Fake data

        if (IsLoading) return;

        try
        {
            IsLoading = true;
            var products = await _productRepository.GetAllProductsAsync(IdRestau);
            Products?.Clear();
            foreach (var product in products)
            {
                Products?.Add(product);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading products: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    #endregion



                    #region <-------------> CREATE <------------->

    [RelayCommand]
    private async Task AddNewOrderAsync()
    {
        await LoadProductsAsync();
        var dbg = Products;
        var popup = new AddNewOrderPopup
            (
                Order,
                Products,
                TableNbr,
                IdRestau,
                _orderRepository
            );

        await MopupService.Instance.PushAsync(popup);
    }

    #endregion

}
