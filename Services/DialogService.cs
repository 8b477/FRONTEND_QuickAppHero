
namespace FRONTEND_QuickAppHero.Services
{
    public class DialogService
    {
        public static async Task DisplayAlert(string title, string message, string cancel)
        {
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert(title, message, cancel);
            }
        }

        public static async Task<bool> DisplayConfirmation(string title, string message, string accept, string cancel)
        {
            if (Application.Current?.MainPage == null)
                return false;

            return await Application.Current.MainPage.DisplayAlert(title, message, accept, cancel);
        }     
    }
}
