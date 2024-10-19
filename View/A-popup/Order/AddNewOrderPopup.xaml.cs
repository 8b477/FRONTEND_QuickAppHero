using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

using Mopups.Pages;
using Mopups.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace FRONTEND_QuickAppHero.View;

public partial class AddNewOrderPopup : PopupPage, INotifyPropertyChanged
{
    // <--------------------------------> TODO <-------------------------------->
    // Enable user to add more of one product by order 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly OrderRepository _orderRepository;

    public AddNewOrderPopup(AddOrderDto order, List<ProductDto> products, List<int> tableNbr, int idRestau, OrderRepository orderRepository)
    {
        InitializeComponent();

        Order = order;
        Products = products;
        TableNrb = tableNbr;
        _idRestau = idRestau;
        _orderRepository = orderRepository;

        BindingContext = this;
    }

    #endregion



    #region <-------------> VARIABLE <------------->

    public event PropertyChangedEventHandler PropertyChanged;

    private List<int> _productConvertInt = [];

    private int _idRestau;

    private AddOrderDto _order;
    public AddOrderDto Order
    {
        get => _order;
        set
        {
            SetProperty(ref _order, value);
        }
    }

    private List<ProductDto> _products;
    public List<ProductDto> Products
    {
        get => _products;
        set
        {
            SetProperty(ref _products, value);
        }
    }

    private List<int> _tableNrb;
    public List<int> TableNrb
    {
        get => _tableNrb;
        set
        {
            SetProperty(ref _tableNrb, value);
        }
    }

    private ProductDto _selectedProduct;
    public ProductDto SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            SetProperty(ref _selectedProduct, value);
        }
    }

    #endregion



    #region <-------------> SAVE <------------->

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            _productConvertInt.Add(SelectedProduct.ProductID);
            
            AddOrderDto orderDto = new
                (
                    TableNrb[0],
                    _productConvertInt
                );

            await _orderRepository.AddOrder(orderDto,_idRestau);
            await MopupService.Instance.PopAsync();

            var navigationParameter = new Dictionary<string, object>
            {
                { "id", _idRestau }
            };
            await Shell.Current.GoToAsync("orders", navigationParameter);

        }
        catch (Exception)
        {
            DialogService.DisplayAlert("Error", "An error occurred while saving. Please try again.", "OK");
        }
    }

    #endregion



    #region <-------------> CANCEL <------------->

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await MopupService.Instance.PopAsync();
    }

    #endregion



    #region <-------------> TOOLS <------------->

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    #endregion

}