
namespace FRONTEND_QuickAppHero.Services
{
    public class DialogService
    {
        public Task DisplayAlert(string title, string message, string cancel)
        {
            return Application.Current?.MainPage?.DisplayAlert(title, message, cancel) ?? Task.CompletedTask;
        }

        public Task<bool> DisplayAlert(string title, string message, string accept, string cancel)
        {
            return Application.Current?.MainPage?.DisplayAlert(title, message, accept, cancel) ?? Task.FromResult(false);
        }
    }
}
