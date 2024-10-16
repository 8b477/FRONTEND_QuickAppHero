using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FRONTEND_QuickAppHero.Models.DTO.StaffDtos;
using FRONTEND_QuickAppHero.Models.Repository;
using FRONTEND_QuickAppHero.View;

using Mopups.Services;


namespace FRONTEND_QuickAppHero.ViewModels
{
    [QueryProperty("StaffId","id")]
    public partial class StaffByIdDetailViewModel : ObservableObject
    {
        private readonly StaffRepository _staffRepository;
        public StaffByIdDetailViewModel()
        {
            _staffRepository = new StaffRepository();
        }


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

        [ObservableProperty]
        private GetStaffDto _staffDto;


        [RelayCommand]
        private async Task LoadStaffById()
        {
            if(int.TryParse(StaffId, out int idStaff))
            {
                var result = await _staffRepository.GetById(idStaff)
                    ??
                    throw new ArgumentNullException("result", "la valeur récupérer est null, dans ViewModel -> StaffByIdDetailViewModel");

                StaffDto = result;
            }
        }


        [RelayCommand]
        private async Task ModifierPopup()
        {
            if (StaffDto != null)
            {
                var popup = new ModifierStaffPopup(
                    StaffDto.Id.ToString(),
                    StaffDto.Name,
                    StaffDto.Role.ToString()
                );
                await MopupService.Instance.PushAsync(popup);
            }
        }

    }
}
