using Mopups.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;
using FRONTEND_QuickAppHero.View;


namespace FRONTEND_QuickAppHero.ViewModels
{
    [QueryProperty("IdRestau", "idRestau")]
    [QueryProperty("IdProduct", "id")]
    public partial class GetProductDetailViewModel : ObservableObject
    {
        // <--------------------------------> TODO <-------------------------------->
        // UPDATE :
        // -> Need to add default value for Category list when product is modified
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        private readonly ProductRepository _productRepository;
        public GetProductDetailViewModel()
        {
            _productRepository = new();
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

        #endregion



        #region <-------------> LOAD <------------->

        [RelayCommand]
        private async Task LoadProduct()
        {
            if (!int.TryParse(IdProduct, out int id))
                throw new ArgumentException("Erreur de conversion, impossible de convertir le string en int, dans la méthode LoadProduct dans la classe GetProductDetailViewModel", "param : IdProduct");

            if (id == 0)
                throw new ArgumentException("Erreur : l'id est égal à zéro dans la méthode LoadProduct() dans la classe GetProductDetailViewModel", "param : id");

            Product = await _productRepository.GetProductAsync(id);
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
                    Product.Categories,
                    restauId,
                    _productRepository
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

            bool response = await _productRepository.Delete(id);

            if (!response)
            {
                DialogService.DisplayAlert("Erreur", "Le Produit n'a pas été supprimé", "OK");
            }
            else
            {
                DialogService.DisplayAlert("Succès", "Le Produit a été correctement supprimé", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }

        #endregion

    }
}
