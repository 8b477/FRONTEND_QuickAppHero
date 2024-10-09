using FRONTEND_QuickAppHero.ViewModels.OwnerViewModels;

namespace FRONTEND_QuickAppHero.View.OwnerViews;

public partial class GetAllOwnersPage : ContentPage
{
    public GetAllOwnersPage()
    {
        InitializeComponent();

        BindingContext = new OwnerViewModel();


        if (BindingContext is OwnerViewModel viewModel)
        {
            viewModel.GetAllOwnersAsync();
        }
    }


}