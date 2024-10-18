using FRONTEND_QuickAppHero.Models.DTO.ProductDtos;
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
    private int _idRestau;
    private string _name;
    private string _description;
    private double _price;
    private Categories _category;
    private List<int> categoriesConvert = [];
    private readonly ProductRepository _productRepository;




    public int IdRestau
    {
        get => _idRestau;
        set => SetProperty(ref _idRestau, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public double Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }


    public Categories Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }


    public AddNewProductPopup(int idRestau, ProductRepository productRepo)
    {
        InitializeComponent();
        IdRestau = idRestau;
        BindingContext = this;

        _productRepository = productRepo ?? throw new ArgumentNullException(nameof(productRepo));
    }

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

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await MopupService.Instance.PopAsync();
    }

    public event PropertyChangedEventHandler PropertyChanged;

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
}
