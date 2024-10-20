using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class OrdersView : ContentPage
{
    private readonly OrderViewModel _vm;
    public OrdersView(OrderViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
}