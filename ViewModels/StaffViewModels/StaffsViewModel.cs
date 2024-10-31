using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Enumerations;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;
using FRONTEND_QuickAppHero.View.A_popup.Staff;
using Mopups.Services;

namespace FRONTEND_QuickAppHero.ViewModels
{
    [QueryProperty("RestaurantId", "id")]
    public partial class StaffsViewModel : ObservableObject
    {
        // <--------------------------------> TODO <-------------------------------->
        // 
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        public readonly StaffRepository _repository;
        public StaffsViewModel(StaffRepository repository)
        {
            _repository = repository;
            WeakReferenceMessenger.Default.Register<StaffEditMessaging>(this, async (r, message) =>
            {
                await LoadStaff();
            });
        }

        #endregion



        #region <-------------> VARIABLE <------------->

        [ObservableProperty]
        private List<StaffDto>? _staffs;

        [ObservableProperty]
        private List<StaffDto>? _displayedStaffs;

        [ObservableProperty]
        private int _filter = 0;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private Roles _role;

        [ObservableProperty]
        private DateTime _startDate;

        [ObservableProperty]
        private bool _isLoading = false;

        private int _restaurantId;
        public int RestaurantId
        {
            get => _restaurantId;
            set
            {
                _restaurantId = value;
                LoadStaffCommand.Execute(null);
            }
        }

        #endregion



        #region <-------------> LOAD <------------->

        [RelayCommand]
        private async Task LoadStaff()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                Staffs = await _repository.GetAllStaffAsync(RestaurantId);
                DisplayedStaffs = Staffs;
                Filter = 0;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                IsLoading = false;
            }
        }

        #endregion



        #region <-------------> CREATE <------------->

        [RelayCommand]
        private async Task AddNewStaffpopup()
        {
            var popup = new AddNewStaffpopup(
                RestaurantId,
                Name,
                Role,
                StartDate,
                _repository
               );
            await MopupService.Instance.PushAsync(popup);
        }

        #endregion



        #region <-------------> GET <------------->

        [RelayCommand]
        public async Task GetStaffById(StaffDto staff)
        {
            await Shell.Current.GoToAsync($"staff?id={staff.Id}&restaurantId={RestaurantId}");
        }

        #endregion

        #region <-------------> Change Filter <-------------->
        [RelayCommand]
        private void SetFilter(string value)
        {
            int number;
            bool succes = int.TryParse(value, out number);

            if (succes)
            {
                Filter = number;
            }
        }
        partial void OnFilterChanged(int value)
        {
            if (value == 0)
            {
                DisplayedStaffs = Staffs;
            }
            else
            {
                Roles role = (Roles)value;
                DisplayedStaffs = Staffs?.Where(s => s.Role == role).ToList();
            }
        }
        #endregion
    }
}

