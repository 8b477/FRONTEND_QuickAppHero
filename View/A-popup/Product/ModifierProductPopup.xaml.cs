using FRONTEND_QuickAppHero.Models.DTO.CategoryDtos;
using FRONTEND_QuickAppHero.Models.DTO.ProductDtos;
using FRONTEND_QuickAppHero.Models.Enumerations;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

using Mopups.Pages;
using Mopups.Services;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;


namespace FRONTEND_QuickAppHero.View;

    public partial class ModifierProductPopup :  PopupPage, INotifyPropertyChanged
    {
        private readonly ProductRepository _productRepo;

        private int _idProduct;
        private int _restauId;
        private string _name;
        private string _description;
        private double _price;
        private List<CategoryDto> _categories;
        private Categories _cateEnum;

        public int IdProduct
        {
            get => _idProduct;
            set => SetProperty(ref _idProduct, value);
        }

        public int RestauId
        {
            get => _restauId;
            set => SetProperty(ref _restauId, value);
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

        public List<CategoryDto> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        public Categories CateEnum
        {
            get => _cateEnum;
            set => SetProperty(ref _cateEnum, value);
        }


        public ModifierProductPopup(int idProduct, string name, string desc, double price, List<CategoryDto> categories,int restauId, ProductRepository productRepo)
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
                _productRepo = productRepo ?? throw new ArgumentNullException(nameof(productRepo));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in ModifierStaffPopup constructor: {ex}");
                throw;
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {

                List<int> cateId = new (){ (int)CateEnum };
                UpProductDto productDto = new (IdProduct, Name, Description,Price, cateId);

                bool result = await _productRepo.EditProduct(productDto);

                if (!result)
                    DialogService.DisplayAlert("Error", "Mise à jour échoué, veuillez recomencer", "OK");

                await MopupService.Instance.PopAsync();
                await Shell.Current.GoToAsync($"products?id={RestauId}");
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