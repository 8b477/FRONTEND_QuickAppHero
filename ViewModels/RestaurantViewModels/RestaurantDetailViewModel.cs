using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.Services;

namespace FRONTEND_QuickAppHero.ViewModels
{
    public partial class RestaurantDetailViewModel : ObservableObject, IQueryAttributable
    {
        // <--------------------------------> TODO <-------------------------------->
        // 
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        private readonly RestaurantRepository _repository;
        private readonly IMessenger _messenger;
        public RestaurantDetailViewModel(RestaurantRepository repository, IMessenger messenger)
        {
            _repository = repository;
            _messenger = messenger;
        }

        #endregion



        #region <-------------> VARIABLE <------------->

        [ObservableProperty]
        private RestaurantDto _restaurant;

        async partial void OnRestaurantChanged(RestaurantDto value)
        {
            await LoadRestaurant();
        }

        [ObservableProperty]
        private string _newName = string.Empty;

        [ObservableProperty]
        private int _newTables_qnt;

        [ObservableProperty]
        private bool _dialogIsOpen = false;

        [ObservableProperty]
        private bool _isLoading = false;

        [ObservableProperty]
        private bool _tableModIsVisible = false;

        [ObservableProperty]
        private bool _currentTablesVisible = true;

        [ObservableProperty]
        private int _currentTableQuantity;

        #endregion

        


        #region <-------------> LOAD <------------->

        [RelayCommand]
        private async Task LoadRestaurant()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;

                Restaurant = await _repository.GetById(Restaurant.Id);
                NewName = Restaurant.Name;
                NewTables_qnt = Restaurant.TableQuantity;
                CurrentTableQuantity = Restaurant.TableQuantity;
                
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

                await _repository.EditRestaurant(dto, Restaurant.Id);
                
                DialogService.DisplayAlert("Success", "Le restaurant as bien été modifiè", "ok");
                SwitchDialog();
            }
        }

        [RelayCommand]
        private async Task EditTables()
        {
            if(NewTables_qnt <= 0)
            {
                DialogService.DisplayAlert("Quantitè de tables invalide", "Veuillez introduire une quantitè de table superieure a 0 et un nom de restaurant.", "ok");
            }
            else
            {
                EditTablesQntDto dto = new EditTablesQntDto
                {
                    Tables_qnt = NewTables_qnt
                };

                await _repository.EdtTablesQuantity(dto, Restaurant.Id);

                CurrentTableQuantity = NewTables_qnt;
                Restaurant.TableQuantity = CurrentTableQuantity;
                
                
                CurrentTablesVisible = !CurrentTablesVisible;
                TableModIsVisible = !TableModIsVisible;
                

                DialogService.DisplayAlert("Success", "La quantitè de tables as bien été modifiè", "ok");
                SwitchDialog();
            }
        }

        #endregion

        #region Booleans

        [RelayCommand]
        private async Task OpenModTablesField()
        {
            CurrentTablesVisible = !CurrentTablesVisible;
            TableModIsVisible = !TableModIsVisible;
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
                await Shell.Current.GoToAsync($"products?id={Restaurant.Id}");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [RelayCommand]
        public async Task NavigateToOrders()
        {
            if (Restaurant.Id != 0)
            {
                var navigationParameter = new Dictionary<string, object>
                {
                    { "id", Restaurant.Id }
                };

                await Shell.Current.GoToAsync("orders", navigationParameter);
            }
        }

        #endregion



        #region <-------------> DELETE <------------->

        [RelayCommand]
        private async Task DeleteRestaurant(int idRestau)
        {
            if (idRestau == 0) return;

            // Demande de confirmation
            bool userConfirmed = await DialogService.DisplayConfirmation(
                "Confirmation",
                "Êtes-vous sûr de vouloir supprimer ce restaurant ?",
                "Oui",
                "Non"
            );

            if (!userConfirmed)
                return;

            bool isDeleted = await _repository.DeleteRestau(idRestau);
            if (!isDeleted)
            {
                await DialogService.DisplayAlert("Erreur", "Une erreur s'est produite, veuillez recommencer", "OK");
                return;
            }

            _messenger.Send(new RestaurantDeletedMessage());
            await Shell.Current.GoToAsync("..");
            await DialogService.DisplayAlert("Succès", "Le restaurant a été correctement supprimé", "OK");
        }

        #endregion



        #region <-------------> TOOLS <------------->

        [RelayCommand]
        private void SwitchDialog()
        {
            DialogIsOpen = !DialogIsOpen;
        }

        #endregion


        #region

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query is null || query.Count == 0)
                throw new ArgumentNullException("query", "Value recovery is null");

            if (query.ContainsKey("restaurantDto"))
            {
                if (query["restaurantDto"] is RestaurantDto dto)
                {
                    Restaurant = dto;
                }
            }
            var dbg = Restaurant;
        }

        #endregion
    }
}