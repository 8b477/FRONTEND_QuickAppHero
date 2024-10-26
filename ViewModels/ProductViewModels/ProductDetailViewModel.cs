using Mopups.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;
using FRONTEND_QuickAppHero.View;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Messaging;


namespace FRONTEND_QuickAppHero.ViewModels
{
    [QueryProperty("IdRestau", "idRestau")]
    [QueryProperty("IdProduct", "id")]
    public partial class ProductDetailViewModel : ObservableObject
    {
        // <--------------------------------> TODO <-------------------------------->
        // UPDATE :
        // -> Need to add manager error
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly IMessenger _messenger;
        public ProductDetailViewModel(
            ProductRepository productRepository,
            CategoryRepository categoryRepository,
            IMessenger messenger)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _messenger = messenger;

            Categories = [];
            
            _messenger.Register<ProductModifiedMessage>(this, async (r, m) =>
            {
                await LoadProduct();
            });
        }

        #endregion



        #region <-------------> VARIABLE <------------->

        private string _idRestau;
        public string IdRestau
        {
            get => _idRestau;
            set => _idRestau = value;
        }

        private string _idProduct;
        public string IdProduct
        {
            get => _idProduct;
            set
            {
                _idProduct = value;
                LoadProductCommand.Execute(null);
            }
        }

        private ProductDto? _product;
        public ProductDto? Product
        {
            get => _product;
            set
            {
                if (_product != value)
                {
                    _product = value;
                    OnPropertyChanged(nameof(Product));
                }
            }
        }

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private ObservableCollection<CategoryDto> _categories;
        #endregion



        #region <-------------> LOAD <------------->

        [RelayCommand]
        private async Task LoadProduct()
        {
            try
            {
                IsLoading = true;

                if (!int.TryParse(IdProduct, out int id))
                    throw new ArgumentException("Erreur de conversion, impossible de convertir le string en int, dans la méthode LoadProduct dans la classe GetProductDetailViewModel", "param : IdProduct");

                if (id == 0)
                    throw new ArgumentException("Erreur : l'id est égal à zéro dans la méthode LoadProduct() dans la classe GetProductDetailViewModel", "param : id");

                Product = await _productRepository.GetProductAsync(id);
                await LoadCategories();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                IsLoading = false;
            }
        }


        private async Task LoadCategories()
        {
            var categories = await _categoryRepository.GetAllCategoriesAsync();

            Categories?.Clear();

            foreach (var cate in categories)
            {
                Categories?.Add(cate);
            }
        }

        #endregion



        #region <-------------> UPDATE <------------->

        [RelayCommand]
        private async Task ModifierPopup()
        {
            bool conversion = int.TryParse(IdProduct, out int productId);
            bool conversion2 = int.TryParse(IdRestau, out int restauId);

            if (Product != null && conversion && conversion2)
            {
                var popup = new ModifierProductPopup(
                    productId,
                    Product.ProductName,
                    Product.ProductDescription,
                    Product.ProductPrice,
                    Product.Category,
                    Categories,
                    restauId,
                    _productRepository,
                    _messenger
                );
                await MopupService.Instance.PushAsync(popup);
            }
        }

        #endregion



        #region <-------------> DELETE <------------->

        [RelayCommand]
        private async Task Delete()
        {
            if (!int.TryParse(IdProduct, out int id))
                return;

            if (!int.TryParse(IdRestau, out int idRestau))
                return;

            bool response = await _productRepository.Delete(id);

            if (!response)
            {
                DialogService.DisplayAlert("Erreur", "Le Produit n'a pas été supprimé", "OK");
            }
            else
            {
                DialogService.DisplayAlert("Succès", "Le Produit a été correctement supprimé", "OK");
                _messenger.Send(new ProductDeletedMessage(idRestau));
                await Shell.Current.GoToAsync("..");
            }
        }

        #endregion

    }
}
