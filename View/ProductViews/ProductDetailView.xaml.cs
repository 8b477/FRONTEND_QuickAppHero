using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class ProductDetailView : ContentPage
{
	private readonly ProductDetailViewModel _vm;
    public ProductDetailView(ProductDetailViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = _vm;
	}
}