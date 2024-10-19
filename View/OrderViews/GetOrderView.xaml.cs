using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetOrderView : ContentPage
{
    private readonly GetOrderViewModel _vm;
    public GetOrderView(GetOrderViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
}