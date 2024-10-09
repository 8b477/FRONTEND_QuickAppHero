using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.ProductDtos;
using FRONTEND_QuickAppHero.Models.DTO.RestaurantDto;
using FRONTEND_QuickAppHero.Models.DTO.StaffDtos;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;
using FRONTEND_QuickAppHero.View.ProductViews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FRONTEND_QuickAppHero.ViewModels.RestaurantViewModels
{
    [QueryProperty(nameof(RestaurantId), "id")]
    public partial class RestaurantByIdDetailViewModel : ObservableObject
    {
        private readonly RestaurantRepository _repository;
        private readonly DialogService _dialogService;

        // public RestaurantByIdDetailViewModel(INavigation navigation)
        public RestaurantByIdDetailViewModel()
        {
            _repository = new RestaurantRepository();
            _dialogService = new DialogService();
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

        [ObservableProperty]
        private string _newName = string.Empty;

        [ObservableProperty]
        private int _newTables_qnt;

        [ObservableProperty]
        private bool _dialogIsOpen = false;

        [RelayCommand]
        private async Task LoadRestaurant()
        {
            Restaurant = await _repository.GetById(RestaurantId);
            NewName = Restaurant.Name;
            NewTables_qnt = Restaurant.TableQuantity;
        }

        [RelayCommand]
        private async Task EditRestaurant()
        {
            if (string.IsNullOrEmpty(NewName) || NewTables_qnt <= 0)
            {
                await _dialogService.DisplayAlert("Nom ou quantitè de tables invalide",
                    "Veuillez introduire une quantitè de table superieure a 0 et un nom de restaurant.", "OK");

            }
            else
            {

                EditRestaurantDto dto = new EditRestaurantDto
                {
                    Name = NewName,
                    Tables_qnt = NewTables_qnt
                };

                await _repository.EditRestaurant(dto, RestaurantId);
                await _dialogService.DisplayAlert("Success", "Le restaurant as bien été modifiè", "ok");
                SwitchDialog();
            }
        }

        [RelayCommand]
        public async Task NavigateToHome()
        {
            // await Shell.Current.GoToAsync("///GetView");
            await Shell.Current.GoToAsync($"{nameof(GetRestaurantViewModel)}");
        }

        [RelayCommand]
        private async Task GetStaffs(GetOneCompleteDto dto)
        {
            await Shell.Current.GoToAsync($"staffList?id={dto.Id}");
        }


        public async Task NavigateToProducts()
        {
            // await _navigation.PushAsync(new );
            try
            {
                await Shell.Current.GoToAsync($"{nameof(GetProductsView)}?id={RestaurantId}");

            }
            catch (System.Exception ex)
            {
                var msg = ex;
                throw new Exception(ex.Message);

            }
        }

        [RelayCommand]
        private void SwitchDialog()
        {
            DialogIsOpen = !DialogIsOpen;
        }


    }
}
