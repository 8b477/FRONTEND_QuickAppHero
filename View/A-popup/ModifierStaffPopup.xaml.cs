using Mopups.Pages;
using Mopups.Services;

namespace FRONTEND_QuickAppHero.View;

public partial class ModifierStaffPopup : PopupPage
{
    public ModifierStaffPopup(string id, string name, string role)
    {
        InitializeComponent();
        BindingContext = new { Id = id, Name = name, Role = role };
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Ici, vous pouvez ajouter la logique pour sauvegarder les modifications
        await MopupService.Instance.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await MopupService.Instance.PopAsync();
    }
}
