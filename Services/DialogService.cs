
namespace FRONTEND_QuickAppHero.Services
{
    public class DialogService
    {
        public static async void DisplayAlert(string title, string message, string cancel)
        {
            await Application.Current?.MainPage?.DisplayAlert(title, message, cancel);
        }
    }
}
