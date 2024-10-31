using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mopups.Services;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;
using FRONTEND_QuickAppHero.Services;
using CommunityToolkit.Mvvm.Messaging;
using FRONTEND_QuickAppHero.View.A_popup.Staff;


namespace FRONTEND_QuickAppHero.ViewModels
{
    [QueryProperty("StaffId", "id")]
    [QueryProperty("RestaurantId", "restaurantId")]
    public partial class StaffDetailViewModel : ObservableObject
    {
        // <--------------------------------> TODO <-------------------------------->
        // Faire les filtre
        // Faire les DTO Des Staff
        // Afficher Role
        // Afficher Nom
        // Afficher Date D'engagement
        // Modiffier Profile avec prestations (front + back)
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        private readonly StaffRepository _staffRepository;
        public StaffDetailViewModel(StaffRepository staffRepository)
        {
            _staffRepository = staffRepository;
            WeakReferenceMessenger.Default.Register<StaffEditMessaging>(this, async (r, message) =>
            {
                await LoadStaffById();
            });
        }

        #endregion



        #region <-------------> VARIABLE <------------->

        private string _staffId;
        public string StaffId
        {
            get => _staffId;
            set
            {
                _staffId = value;
                LoadStaffByIdCommand.Execute(null);
            }
        }

        private string _restaurantId;
        public string RestaurantId
        {
            get => _restaurantId;
            set => _restaurantId = value;

        }

        [ObservableProperty]
        private StaffDto _staffDto;

        [ObservableProperty]
        private bool _isLoading = false;

        // proprietè pour formatter la date/heure en date uniquement
        public string StartDateFormatted => StaffDto?.StartDate.ToString("dd/MM/yyyy") ?? string.Empty;

        // mettre a jour la formattation a chaque changement de staff
        partial void OnStaffDtoChanged(StaffDto value)
        {
            OnPropertyChanged(nameof(StartDateFormatted));
        }

        #endregion



        #region <-------------> LOAD <------------->

        [RelayCommand]
        private async Task LoadStaffById()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;

                if (int.TryParse(StaffId, out int idStaff))
                {
                    var result = await _staffRepository.GetById(idStaff)
                        ??
                        throw new ArgumentNullException("result", "la valeur récupérer est null, dans ViewModel -> StaffByIdDetailViewModel");

                    StaffDto = result;
                    
                }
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
        private async Task ModifierPopup()
        {
            bool conversion = int.TryParse(RestaurantId, out int restauId);

            if (StaffDto != null && conversion)
            {
                var popup = new ModifierStaffPopup(
                    StaffDto.Id,
                    StaffDto.Name,
                    StaffDto.Role,
                    restauId,
                    _staffRepository
                );
                await MopupService.Instance.PushAsync(popup);
            }
        }

        #endregion



        #region <-------------> DELETE <------------->

        [RelayCommand]
        private async Task Delete(int idStaff)
        {
            try
            {
                // Confirmation De Supression
                // Pour avoir le oui a gauche et le non a droite dans le display alert
                // Non = true / / Oui = False => 
                bool answer = await Shell.Current.DisplayAlert("Voulez-vous vraiments supprimé ce staff", "La supression de ce staff sera irreversible", "Non", "Oui");

                if (!answer)
                {
                    await _staffRepository.Delete(idStaff);
                    await Shell.Current.GoToAsync($"..");
                }
            }
            catch (Exception)
            {
                DialogService.DisplayAlert("Erreur", "Il y a eu un probleme lors de la Supression de ce staff", "OK");
            }
        }

        #endregion

    }
}
