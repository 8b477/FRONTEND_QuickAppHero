using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Enumerations;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

using Mopups.Pages;
using Mopups.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FRONTEND_QuickAppHero.View;

public partial class AddNewStaffpopup : PopupPage, INotifyPropertyChanged
{
    // <--------------------------------> TODO <-------------------------------->
    // 
    // <--------------------------------> **** <-------------------------------->



    #region <-------------> DEPENDENCY <------------->

    private readonly StaffRepository _staffRepository;

    public AddNewStaffpopup(int idRestau, string name, Roles role, StaffRepository staffRepo)
    {
        InitializeComponent();

        BindingContext = this;

        IdRestau = idRestau;
        Name = name;
        Role = role;
        _staffRepository = staffRepo ?? throw new ArgumentNullException(nameof(staffRepo));
    }

    #endregion



    #region <-------------> VARIABLE <------------->

    public event PropertyChangedEventHandler PropertyChanged;

    private int _idRestau;
    public int IdRestau
    {
        get => _idRestau;
        set => SetProperty(ref _idRestau, value);
    }


    private string _name;
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }


    private Roles _role;
    public Roles Role
    {
        get => _role;
        set => SetProperty(ref _role, value);
    }

    #endregion



    #region <-------------> SAVE <------------->

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            CreateStaffDto staffDto = new(IdRestau, Name, Role);
            await _staffRepository.AddStaff(staffDto);
            await MopupService.Instance.PopAsync();
            await Shell.Current.GoToAsync($"staffs?id={IdRestau}");
        }
        catch (Exception)
        {
            DialogService.DisplayAlert("Error", "An error occurred while saving. Please try again.", "OK");
        }
    }

    #endregion



    #region <-------------> CANCEL <------------->

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await MopupService.Instance.PopAsync();
    }

    #endregion



    #region <-------------> TOOLS <------------->

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    #endregion

}
