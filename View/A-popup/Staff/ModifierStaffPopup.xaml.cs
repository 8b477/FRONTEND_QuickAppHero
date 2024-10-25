using CommunityToolkit.Mvvm.Messaging;
using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Enumerations;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;
using FRONTEND_QuickAppHero.View.A_popup.Staff;
using Mopups.Pages;
using Mopups.Services;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace FRONTEND_QuickAppHero.View
{
    public partial class ModifierStaffPopup : PopupPage, INotifyPropertyChanged
    {
        // <--------------------------------> TODO <-------------------------------->
        // 
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        private readonly StaffRepository _staffRepository;

        public ModifierStaffPopup(int id, string name, Roles role, int idRestaurant, StaffRepository staffRepo)
        {
            try
            {
                InitializeComponent();

                BindingContext = this;

                IdStaff = id;
                Name = name ?? string.Empty;
                Role = role;
                IdRestau = idRestaurant;
                _staffRepository = staffRepo ?? throw new ArgumentNullException(nameof(staffRepo));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in ModifierStaffPopup constructor: {ex}");
                throw;
            }
        }

        #endregion



        #region <-------------> VARIABLE <------------->

        public event PropertyChangedEventHandler PropertyChanged;

        private int _idStaff;
        public int IdStaff
        {
            get => _idStaff;
            set => SetProperty(ref _idStaff, value);
        }


        private string _name = string.Empty;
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


        private int _idRestau;
        public int IdRestau
        {
            get => _idRestau;
            set => SetProperty(ref _idRestau, value);
        }

        #endregion



        #region <-------------> SAVE <------------->

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {
                var staffDto = new UpdateStaffDto(Name, Role, IdRestau);
                await _staffRepository.Edit(IdStaff, staffDto);
                await MopupService.Instance.PopAsync();
                WeakReferenceMessenger.Default.Send(new StaffEditMessaging("update"));
                // await Shell.Current.GoToAsync($"staffs?id={IdRestau}");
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
}