

using FRONTEND_QuickAppHero.View;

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
