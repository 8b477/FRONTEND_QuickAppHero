

using FRONTEND_QuickAppHero.ViewModels.StaffViewModels;

namespace FRONTEND_QuickAppHero.View.StaffViews;

public partial class GetStaffView : ContentPage
{
    public GetStaffView(GetStaffViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}