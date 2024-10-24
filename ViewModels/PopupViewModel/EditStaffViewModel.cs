using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

namespace FRONTEND_QuickAppHero.ViewModels.PopupViewModel;

public partial class EditStaffViewModel : ObservableObject
{
    private readonly IMessenger _messenger;
    public EditStaffViewModel(IMessenger messenger)
    {
        _messenger = messenger;
    }

    [RelayCommand]
    private void OnSave()
    {
        
    }
}
