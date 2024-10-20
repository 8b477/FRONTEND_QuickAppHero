using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class StaffDetailView : ContentPage
{
	private readonly StaffDetailViewModel _vm;
	public StaffDetailView(StaffDetailViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = _vm;
	}
}