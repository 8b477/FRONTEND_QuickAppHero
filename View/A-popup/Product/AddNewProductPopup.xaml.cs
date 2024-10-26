using CommunityToolkit.Mvvm.Messaging;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

using Mopups.Pages;
using Mopups.Services;

using System.Collections.ObjectModel;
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
    private readonly IMessenger _messenger;
    public AddNewProductPopup(
        int idRestau,
        ProductRepository productRepo,
        ObservableCollection<CategoryDto> categories,
        IMessenger messenger
        )
    {
        InitializeComponent();
        IdRestau = idRestau;
        BindingContext = this;
        Categories = categories;
        _messenger = messenger;
        _productRepository = productRepo ?? throw new ArgumentNullException(nameof(productRepo));
    }

    #endregion



    #region <-------------> VARIABLE <------------->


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


    private ObservableCollection<CategoryDto> _categories;
    public ObservableCollection<CategoryDto> Categories
    {
        get => _categories;
        set => SetProperty(ref _categories, value);
    }


    private CategoryDto _category;
    public CategoryDto Category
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
            var validationErrors = new List<string>();

            if (string.IsNullOrWhiteSpace(Name))
                validationErrors.Add("Le champ 'Nom' est requis");

            if (string.IsNullOrWhiteSpace(Description))
                validationErrors.Add("Le champ 'Description' est requis");

            if (Price <= 0)
                validationErrors.Add("Le champ 'Prix' est requis et ne peut pas être négatif");

            if (Category == null)
                validationErrors.Add("Le champ 'Categorie' est requis");

            if (validationErrors.Any())
            {
                DialogService.DisplayAlert("Erreur", string.Join("\n", validationErrors), "OK");
                return;
            }

            var productDto = new AddProductDto(
                Name,
                Description,
                Price,
                Category?.IdCategory 
                ?? 
                throw new ArgumentNullException("Category.IdCategory","Is null in AddNewProductView.xaml.cs"),
                IdRestau
            );

            await _productRepository.AddProduct(productDto);

            _messenger.Send(new ProductAddedMessage(IdRestau));

            await MopupService.Instance.PopAsync();
        }
        catch (Exception)
        {
            DialogService.DisplayAlert("Error", "Une erreur est survenue lors de l'enregistrement.", "OK");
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
