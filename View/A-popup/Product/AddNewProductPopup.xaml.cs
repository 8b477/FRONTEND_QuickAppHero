using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Enumerations;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

using Mopups.Pages;
using Mopups.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FRONTEND_QuickAppHero.View;

public partial class AddNewProductPopup : PopupPage, INotifyPropertyChanged
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly ProductRepository _productRepository;

    public AddNewProductPopup(int idRestau, ProductRepository productRepo)
    {
        InitializeComponent();
        IdRestau = idRestau;
        BindingContext = this;

        _productRepository = productRepo ?? throw new ArgumentNullException(nameof(productRepo));
    }

    #endregion



    #region <-------------> VARIABLE <------------->

    private List<int> categoriesConvert = [];

    public event PropertyChangedEventHandler PropertyChanged;

    private int _idRestau;
    public int IdRestau
    {
        get => _idRestau;
        set => SetProperty(ref _idRestau, value);
    }


    private string _name;
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }


    private string _description;
    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }


    private double _price;
    public double Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }


    private Categories _category;
    public Categories Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    #endregion



    #region <-------------> SAVE <------------->

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            categoriesConvert.Add((int)Category);

            AddProductDto productDto = new
                (
                    Name,
                    Description,
                    Price,
                    categoriesConvert,
                    IdRestau
                );

            await _productRepository.AddProduct(productDto);
            await MopupService.Instance.PopAsync();
            await Shell.Current.GoToAsync($"products?id={IdRestau}");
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
