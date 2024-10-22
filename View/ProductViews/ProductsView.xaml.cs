using FRONTEND_QuickAppHero.ViewModels;

using System.Collections.ObjectModel;

namespace FRONTEND_QuickAppHero.View;

public partial class ProductsView : ContentPage
{
    private readonly ProductsViewModel _vm;

    public ProductsView(ProductsViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

}