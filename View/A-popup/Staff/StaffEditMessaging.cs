using System;
using CommunityToolkit.Mvvm.Messaging.Messages;
using FRONTEND_QuickAppHero.Models.DTO;

namespace FRONTEND_QuickAppHero.View.A_popup.Staff;

public class StaffEditMessaging : ValueChangedMessage<string>
{
    public StaffEditMessaging(string value) : base(value)
    {
    }
}
