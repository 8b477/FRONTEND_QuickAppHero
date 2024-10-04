using FRONTEND_QuickAppHero.View.LoginPageView;
using FRONTEND_QuickAppHero.ViewModels.LoginViewModel;

namespace FRONTEND_QuickAppHero
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new LoginPageView();          
        }
    }
}
