using CommunityToolkit.Mvvm.Messaging;
using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Enumerations;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;
using FRONTEND_QuickAppHero.View.A_popup.Staff;
using Mopups.Pages;
using Mopups.Services;
using System.Collections.ObjectModel;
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

    public AddNewStaffpopup(int idRestau, string name, Roles role, DateTime startdate, StaffRepository staffRepo)
    {
        InitializeComponent();

        BindingContext = this;

        IdRestau = idRestau;
        Name = name;
        Role = role;
        StartDate = startdate.Date;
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

    private DateTime _startDate;
    public DateTime StartDate
    {
        get => _startDate;
        set => SetProperty(ref _startDate, value);

    }


    private DateTime _hireDate = DateTime.Today;
    public DateTime HireDate
    {
        get => _hireDate;
        set
        {
            _hireDate = value;
        }
    }
    #endregion



    #region <-------------> SAVE <------------->

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        MakeValidation();

        if (errors.Count > 0)
            return;
        
        try
        {
            CreateStaffDto staffDto = new(IdRestau, Name, Role, StartDate);
            await _staffRepository.AddStaff(staffDto);
            await MopupService.Instance.PopAsync();
            WeakReferenceMessenger.Default.Send(new StaffEditMessaging("update"));
        }
        catch (Exception)
        {
            DialogService.DisplayAlert("Error", "An error occurred while saving. Please try again.", "OK");
        }
    }

    #endregion



    #region <-------------> Validations <------------->

    private async void MakeValidation()
    {
        errors.Clear();
        bool isRole = Role > 0 ? true : false;
        if (string.IsNullOrEmpty(Name) || string.IsNullOrWhiteSpace(Name))
        {
            var error = new Label()
            {
                FontSize = 16,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Colors.Red,
                Text = "+ Veuillez remplire le champ Name"
            };
            errors.Add(error);
            NameBorder.Stroke = Brush.Red;
        }
        else
        {
            NameBorder.Stroke = Brush.Green;
        }

        if (!isRole)
        {
            var error = new Label()
            {
                FontSize = 16,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Colors.Red,
                Text = "+ Veuillez Selectionné un rôle"
            };
            errors.Add(error);
            RoleBorder.Stroke = Brush.Red;
        }
        else
        {
            RoleBorder.Stroke = Brush.Green;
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
