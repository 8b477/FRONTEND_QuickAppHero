using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class OwnersView : ContentPage
{
    private readonly OwnerViewModel _vm;
    public OwnersView(OwnerViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
        _vm.GetAllOwnersAsync();
    }
}
