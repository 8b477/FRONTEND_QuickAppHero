using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class GetProductDetail : ContentPage
{

	private readonly GetProductDetailViewModel _vm;
    public GetProductDetail()
	{
		InitializeComponent();
		_vm = new GetProductDetailViewModel();
		BindingContext = _vm;
	}
}