using Maui_Showcase.MVVM.View.External;
using Maui_Showcase.Services.Interfaces;
using Maui_Showcase.Utils;
using Microsoft.Maui.Devices;

namespace Maui_Showcase.Services
{
    public class NavigationService : NotifyPropertyChanged, INavigationService
    {
        private bool _navigationEnabled = true;
        public bool NavigationEnabled
        {
            get => _navigationEnabled;
            set
            {
                _navigationEnabled = value;
                OnPropertyChanged(nameof(NavigationEnabled));
            }
        }

        protected bool CheckInternet()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                //OpenAtencaoPopup(AppResources.toastSemConexao, PopupType.atencao);
                return false;
            }
            return true;
        }

        public async void OpenAtencaoPopup()
        {
            //var popup = new AtencaoPopupPage(this, mensagem, type);

            //await Application.Current.Windows[0].Page.ShowPopupAsync(popup, _shapeNull);
        }

        public async Task NavigateToRegisterPage()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }

        public async Task NavigateBack()
        {
            await Shell.Current.GoToAsync("../");
        }

    }
}
