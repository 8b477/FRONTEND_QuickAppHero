

using FRONTEND_QuickAppHero.Models.Repository;

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FRONTEND_QuickAppHero.ViewModels
{
    [QueryProperty("StaffId","id")]
    public class StaffByIdDetailViewModel
    {
        private readonly StaffRepository _staffRepository;
        private string _staffId;

        public event PropertyChangedEventHandler PropertyChanged;

        public StaffByIdDetailViewModel()
        {
            _staffRepository = new StaffRepository();
        }

        public string StaffId
        {
            get => _staffId;
            set
            {
                if (_staffId != value)
                {
                    _staffId = value;
                    OnPropertyChanged();
                }
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
