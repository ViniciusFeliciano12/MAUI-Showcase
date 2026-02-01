using Maui_Showcase.Services.Interfaces;
using Maui_Showcase.Utils;

namespace Maui_Showcase.MVVM.ViewModel
{
    public class BaseViewModel : NotifyPropertyChanged
    {
        public INavigationService NavigationService { get; set; }

        public BaseViewModel(INavigationService navigation)
        {
            NavigationService = navigation;
        }
    }
}
