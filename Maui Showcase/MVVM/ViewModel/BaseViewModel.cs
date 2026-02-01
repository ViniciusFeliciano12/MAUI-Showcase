using Maui_Showcase.Services.Interfaces;
using Maui_Showcase.Utils;

namespace Maui_Showcase.MVVM.ViewModel
{
    public class BaseViewModel : NotifyPropertyChanged
    {
        #region Interface

        public INavigationService NavigationService { get; set; }

        #endregion

        #region Properties

        private bool _isBusy = false;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged(nameof(IsBusy));
                OnPropertyChanged(nameof(IsNotBusy));
            }
        }

        public bool IsNotBusy
        {
            get => !IsBusy;
        }

        #endregion

        public BaseViewModel(INavigationService navigation)
        {
            NavigationService = navigation;
        }
    }
}
