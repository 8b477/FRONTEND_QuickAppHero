
namespace FRONTEND_QuickAppHero.Services
{
    public class DialogService
    {
        public static void DisplayAlert(string title, string message, string cancel)
        {
            Application.Current?.MainPage?.DisplayAlert(title, message, cancel);
        }
    }
}
