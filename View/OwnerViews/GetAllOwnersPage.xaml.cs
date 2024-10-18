using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetAllOwnersPage : ContentPage
{
    private readonly OwnerViewModel _vm;
    public GetAllOwnersPage(OwnerViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
        _vm.GetAllOwnersAsync();
    }
}
