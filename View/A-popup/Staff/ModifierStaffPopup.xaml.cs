using FRONTEND_QuickAppHero.Models.DTO.StaffDtos;
using FRONTEND_QuickAppHero.Models.Enumerations;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

using Mopups.Pages;
using Mopups.Services;

using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace FRONTEND_QuickAppHero.View
{
    public partial class ModifierStaffPopup : PopupPage, INotifyPropertyChanged
    {
        private readonly StaffRepository _staffRepository;
        private int _idStaff;
        private int _idRestau;
        private string _name = string.Empty;
        private Roles _role;

        public int IdStaff
        {
            get => _idStaff;
            set => SetProperty(ref _idStaff, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public Roles Role
        {
            get => _role;
            set => SetProperty(ref _role, value);
        }

        public int IdRestau
        {
            get => _idRestau;
            set => SetProperty(ref _idRestau, value);
        }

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

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {
                var staffDto = new UpdateStaffDto(Name, Role, IdRestau);
                await _staffRepository.Edit(IdStaff, staffDto);
                await MopupService.Instance.PopAsync();
                await Shell.Current.GoToAsync($"staffs?id={IdRestau}");
            }
            catch (Exception)
            {
                DialogService.DisplayAlert("Error", "An error occurred while saving. Please try again.", "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await MopupService.Instance.PopAsync();
        }

        public event PropertyChangedEventHandler PropertyChanged;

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
    }
}