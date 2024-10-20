using FRONTEND_QuickAppHero.ViewModels;

namespace FRONTEND_QuickAppHero.View;

public partial class LoginView : ContentPage
{
    private readonly LoginViewModel _viewModel;
    public LoginView(LoginViewModel vm)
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