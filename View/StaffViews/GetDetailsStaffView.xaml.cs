using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetDetailsStaffView : ContentPage
{
	private readonly StaffByIdDetailViewModel _vm;
	public GetDetailsStaffView(StaffByIdDetailViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = _vm;
	}
}