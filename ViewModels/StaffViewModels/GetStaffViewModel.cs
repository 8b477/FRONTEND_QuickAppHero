using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.StaffDtos;
using FRONTEND_QuickAppHero.Models.Repository;

namespace FRONTEND_QuickAppHero.ViewModels
{

    [QueryProperty("RestaurantId", "id")]
    public partial class GetStaffViewModel : ObservableObject
    {
        private readonly StaffRepository _repository;

        public GetStaffViewModel()
        {
            _repository = new StaffRepository();
        }

        [ObservableProperty]
        private List<GetStaffDto> _staffs;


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


        [RelayCommand]
        private async Task LoadStaff()
        {
            Staffs = await _repository.GetAllStaffAsync(RestaurantId);
        }


        [RelayCommand]
        public async Task GetStaffById(GetStaffDto staff)
        {
            await Shell.Current.GoToAsync($"staff?id={staff.Id}&restaurantId={RestaurantId}");
        }
    }



}

