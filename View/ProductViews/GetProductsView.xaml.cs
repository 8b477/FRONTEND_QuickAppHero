using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetProductsView : ContentPage
{
    private readonly GetProductsViewModel _vm;
    public GetProductsView(GetProductsViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
}