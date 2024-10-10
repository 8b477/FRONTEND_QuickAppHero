using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetStaffView : ContentPage
{
    public GetStaffView(GetStaffViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}