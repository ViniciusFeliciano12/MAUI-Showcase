using Maui_Showcase.Internal;
using Maui_Showcase.MVVM.View.External;
using Maui_Showcase.Services.Interfaces;
using Maui_Showcase.Utils;

namespace Maui_Showcase.Services
{
    public partial class NavigationService : NotifyPropertyChanged, INavigationService
    {
        #region GlobamParams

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

        #endregion

        #region Basic Navigation

        public async Task NavigateBack()
        {
            await Shell.Current.GoToAsync("../");
        }

        #endregion

        #region ParteExterna

        public async Task NavigateToRegisterPage()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }

        #endregion

        #region ParteInterna

        public void Login()
        {
            Application.Current!.Windows[0].Page = new AppShellInternal();
        }

        #endregion

    }
}
