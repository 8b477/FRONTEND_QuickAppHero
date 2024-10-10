using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class LoginPageView : ContentPage
{
    private LoginViewModel _viewModel;
    public LoginPageView()
    {
        InitializeComponent();
        _viewModel = new LoginViewModel();
        this.BindingContext = _viewModel;

        this.SizeChanged += (s, e) =>
        {
            _viewModel.SetNewScreenWidthCommand.Execute(this.Width);
        };
    }
}