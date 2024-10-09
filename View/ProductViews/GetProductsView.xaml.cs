using FRONTEND_QuickAppHero.ViewModels.ProductViewModels;

namespace FRONTEND_QuickAppHero.View.ProductViews;

public partial class GetProductsView : ContentPage
{
    private readonly GetProductsViewModel _vm;
    public GetProductsView()
    {
        InitializeComponent();
        _vm = new GetProductsViewModel();
        BindingContext = _vm;
    }
}