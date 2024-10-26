using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class ProductsView : ContentPage
{
    private readonly ProductsViewModel _vm;

    public ProductsView(ProductsViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object sender, EventArgs e)
    {
        try
        {
            await _vm.WaitForInitialisation();
        }
        catch (Exception)
        {

        }
    }
}