using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetDetailsStaffView : ContentPage
{
	public GetDetailsStaffView(StaffByIdDetailViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}