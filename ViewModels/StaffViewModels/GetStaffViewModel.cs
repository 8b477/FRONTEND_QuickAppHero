using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.StaffDtos;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

namespace FRONTEND_QuickAppHero.ViewModels.StaffViewModels
{

    [QueryProperty("RestaurantId", "id")]
    public partial class GetStaffViewModel : ObservableObject
    {
        private readonly StaffRepository _repository;
        private readonly DialogService _dialogService;

        public GetStaffViewModel()
        {
            _repository = new StaffRepository();
            _dialogService = new DialogService();
        }

        [ObservableProperty]
        private List<GetStaffDto> _staffs;

        partial void OnStaffsChanged(List<GetStaffDto> value)
        {
            Console.WriteLine($"Staff caricati: {value?.Count}");
        }

        private int _restaurantId;
        public int RestaurantId
        {
            get => _restaurantId;
            set
            {
                _restaurantId = value;
                Console.WriteLine($"RestaurantId value is: {_restaurantId}");
                LoadStaffCommand.Execute(null);
            }
        }


        [RelayCommand]
        private async Task LoadStaff()
        {
            Staffs = await _repository.GetAllStaffAsync(RestaurantId);
        }

        
    }



}

