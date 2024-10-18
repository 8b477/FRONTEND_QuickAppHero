using FRONTEND_QuickAppHero.View;

namespace FRONTEND_QuickAppHero
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;
        public App(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            InitializeComponent();
            MainPage = _serviceProvider.GetRequiredService<LoginPageView>();
        }
    }
}
