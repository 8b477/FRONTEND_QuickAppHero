using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Enumerations;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;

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
        }

        #endregion



        #region <-------------> VARIABLE <------------->

        [ObservableProperty]
        private List<StaffDto>? _staffs;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private Roles _role;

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


    }
}

