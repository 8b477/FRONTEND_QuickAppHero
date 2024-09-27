using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.RestaurantDto;
using FRONTEND_QuickAppHero.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels
{
    [QueryProperty("RestaurantId", "id")]
    public partial class RestaurantByIdDetailViewModel : ObservableObject
    {
        private readonly RestaurantRepository _repository;

        public RestaurantByIdDetailViewModel(RestaurantRepository repo)
        {
            _repository = repo;
        }

        [ObservableProperty]
        private GetOneCompleteDto _restaurant;

        private int _restaurantId;
        public int RestaurantId
        {
            get => _restaurantId;
            set
            {
                _restaurantId = value;
                LoadRestaurantCommand.Execute(null);
            }
        }


        [RelayCommand]
        private async Task LoadRestaurant()
        {
            Restaurant = await _repository.GetById(RestaurantId);
        }

        [RelayCommand]
        private async Task NavigateToHome()
        {
            await Shell.Current.GoToAsync("///GetView");
        }

    }
}
