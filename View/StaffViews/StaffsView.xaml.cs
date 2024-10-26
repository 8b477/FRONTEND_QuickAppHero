using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class StaffsView : ContentPage
{
    private readonly StaffsViewModel _vm;
    public StaffsView(StaffsViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }
}