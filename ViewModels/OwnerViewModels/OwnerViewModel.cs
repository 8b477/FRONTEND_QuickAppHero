using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FRONTEND_QuickAppHero.Models.DTO.OwnerDtos;
using FRONTEND_QuickAppHero.Models.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FRONTEND_QuickAppHero.ViewModels.OwnerViewModels
{
    public partial class OwnerViewModel : ObservableObject
    {
        private readonly OwnerRepository _repository;

        
        [ObservableProperty]
        private List<GetAllOwnerDto> _owners;

        public OwnerViewModel()
        {
            _repository = new OwnerRepository();
        }

        public OwnerViewModel(OwnerRepository repository)
        {
            _repository = repository;
        }

        
        [RelayCommand]
        public async Task GetAllOwnersAsync()
        {
            try
            {
                
                Owners = await _repository.GetAllOwnerAsync();
            }
            catch (Exception ex)
            {
                
                System.Diagnostics.Debug.WriteLine($"Errore durante il caricamento degli owner: {ex.Message}");
            }
        }
    }
}
