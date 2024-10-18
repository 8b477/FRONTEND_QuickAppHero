using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetProductDetail : ContentPage
{
	private readonly GetProductDetailViewModel _vm;
    public GetProductDetail(GetProductDetailViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = _vm;
	}
}