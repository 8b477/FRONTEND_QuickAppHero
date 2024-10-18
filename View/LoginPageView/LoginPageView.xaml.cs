using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class LoginPageView : ContentPage
{
    private readonly LoginViewModel _viewModel;
    public LoginPageView(LoginViewModel vm)
    {
        InitializeComponent();
        _viewModel = vm;
        BindingContext = _viewModel;

        SizeChanged += (s, e) =>
        {
            _viewModel.SetNewScreenWidthCommand.Execute(Width);
        };
    }
}