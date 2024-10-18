using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO;
using FRONTEND_QuickAppHero.Models.Repository;

namespace FRONTEND_QuickAppHero.ViewModels
{
    public partial class OwnerViewModel : ObservableObject
    {
        // <--------------------------------> TODO <-------------------------------->
        // 
        // <--------------------------------> **** <-------------------------------->



        #region <-------------> DEPENDENCY <------------->

        private readonly OwnerRepository _repository;
        public OwnerViewModel(OwnerRepository repository)
        {
            _repository = repository;
        }

        #endregion



        #region <-------------> VARIABLE <------------->

        [ObservableProperty]
        private List<OwnerDto> _owners;

        #endregion



        #region <-------------> GET <------------->

        [RelayCommand]
        public async Task GetAllOwnersAsync()
        {
            try
            {
                Owners = await _repository.GetAllOwnerAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading owner: {ex.Message}");
            }
        }

        #endregion

    }
}
