using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetStaffView : ContentPage
{
    private readonly GetStaffViewModel _vm;
    public GetStaffView(GetStaffViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
}