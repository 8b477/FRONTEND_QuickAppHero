using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

namespace FRONTEND_QuickAppHero.ViewModels
{
    [QueryProperty("RestaurantId", "id")]
    public partial class RestaurantDetailViewModel : ObservableObject
    {
        // <--------------------------------> TODO <-------------------------------->
        // 
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        private readonly RestaurantRepository _repository;
        public RestaurantDetailViewModel(RestaurantRepository repository)
        {
            _repository = repository;
        }

        #endregion



        #region <-------------> VARIABLE <------------->

        [ObservableProperty]
        private RestaurantDto _restaurant;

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

        [ObservableProperty]
        private bool _isLoading = false;

        #endregion



        #region <-------------> LOAD <------------->

        [RelayCommand]
        private async Task LoadRestaurant()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;

                Restaurant = await _repository.GetById(RestaurantId);
                NewName = Restaurant.Name;
                NewTables_qnt = Restaurant.Tables_qnt;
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



        #region <-------------> UPDATE <------------->

        [RelayCommand]
        private async Task EditRestaurant()
        {
            if (string.IsNullOrEmpty(NewName) || NewTables_qnt <= 0)
            {
                DialogService.DisplayAlert("Nom ou quantitè de tables invalide",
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
                DialogService.DisplayAlert("Success", "Le restaurant as bien été modifiè", "ok");
                SwitchDialog();
            }
        }

        #endregion



        #region <-------------> NAVIGATION <------------->

        [RelayCommand]
        private async Task NavigateToStaffs(RestaurantDto dto)
        {
            await Shell.Current.GoToAsync($"staffs?id={dto.Id}");
        }


        [RelayCommand]
        public async Task NavigateToProducts()
        {
            try
            {
                await Shell.Current.GoToAsync($"products?id={RestaurantId}");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [RelayCommand]
        public async Task NavigateToOrders()
        {
            if (RestaurantId != 0)
            {
                var navigationParameter = new Dictionary<string, object>
                {
                    { "id", RestaurantId }
                };

                await Shell.Current.GoToAsync("orders", navigationParameter);
            }
        }

        #endregion



        #region <-------------> TOOLS <------------->

        [RelayCommand]
        private void SwitchDialog()
        {
            DialogIsOpen = !DialogIsOpen;
        }

        #endregion

    }
}