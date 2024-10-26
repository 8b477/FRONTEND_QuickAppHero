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

public partial class ModifierProductPopup : PopupPage, INotifyPropertyChanged
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly ProductRepository _productRepo;
    private readonly IMessenger _messenger;

    public ModifierProductPopup(
        int idProduct,
        string name,
        string desc,
        double price,
        CategoryDto currentCategory,
        ObservableCollection<CategoryDto> categories,
        int restauId,
        ProductRepository productRepo,
        IMessenger messenger)
    {
        try
        {
            InitializeComponent();

            BindingContext = this;
            IdProduct = idProduct;
            Name = name;
            Description = desc;
            Price = price;
            Categories = categories;
            RestauId = restauId;
            CurrentCategory = currentCategory;
            _messenger = messenger;
            _productRepo = productRepo ?? throw new ArgumentNullException(nameof(productRepo));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in ModifierStaffPopup constructor: {ex}");
            throw;
        }
    }


    #endregion



    #region <-------------> VARIABLE <------------->

    public event PropertyChangedEventHandler PropertyChanged;

    private int _idProduct;
    public int IdProduct
    {
        get => _idProduct;
        set => SetProperty(ref _idProduct, value);
    }


    private int _restauId;
    public int RestauId
    {
        get => _restauId;
        set => SetProperty(ref _restauId, value);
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


    private CategoryDto _currentCategory;
    public CategoryDto CurrentCategory
    {
        get => _currentCategory;
        set => SetProperty(ref _currentCategory, value);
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

            if (validationErrors.Any())
            {
                DialogService.DisplayAlert("Erreur", string.Join("\n", validationErrors), "OK");
                return;
            }

            Category ??= CurrentCategory;

            UpProductDto productDto = new(IdProduct, Name, Description, Price, Category.IdCategory);

            bool result = await _productRepo.EditProduct(productDto);


            if (!result)
                DialogService.DisplayAlert("Error", "Mise à jour échoué, veuillez recomencer", "OK");

            _messenger.Send(new ProductModifiedMessage(IdProduct));

            await MopupService.Instance.PopAsync();
        }
        catch (Exception ex)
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