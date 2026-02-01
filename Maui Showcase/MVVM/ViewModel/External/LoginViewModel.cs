using CommunityToolkit.Mvvm.Input;
using Maui_Showcase.MVVM.Model;
using Maui_Showcase.Services.Interfaces;
using Maui_Showcase.Utils;
using Plugin.Fingerprint;
using System.Diagnostics;
using System.Windows.Input;

namespace Maui_Showcase.MVVM.ViewModel.External
{
    public partial class LoginViewModel : BaseViewModel
    {
        #region Interface
        public IRestService RestService { get; set; }

        public ICommand LoginCommand { get; set; }
        public ICommand ChangePasswordVisibility { get; set; }
        public ICommand NavigateToRegisterCommand { get; set; }

        #endregion

        #region Properties

        private string _username = "";
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        private string _password = "";
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        private bool _fingerPrintSupported;
        public bool FingerPrintSupported
        {
            get => _fingerPrintSupported;
            set
            {
                _fingerPrintSupported = value;
                OnPropertyChanged(nameof(FingerPrintSupported));
            }
        }

        private bool _passwordNotVisible = true;
        public bool PasswordNotVisible
        {
            get => _passwordNotVisible;
            set
            {
                _passwordNotVisible = value;
                OnPropertyChanged(nameof(PasswordNotVisible));
            }
        }

        #endregion

        public LoginViewModel(INavigationService navigation, IRestService rest) : base(navigation)
        {
            RestService = rest;

            LoginCommand = new AsyncRelayCommand(Login);
            NavigateToRegisterCommand = new AsyncRelayCommand(NavigateToRegister);
            ChangePasswordVisibility = new Command(item => PasswordNotVisible = !PasswordNotVisible);

            VerifyFingerprintSupport();
        }

        #region Methods

        private async void VerifyFingerprintSupport()
        {
            FingerPrintSupported = await CrossFingerprint.Current.IsAvailableAsync(true);
        }

        private async Task Login()
        {
            IsBusy = true;

            try
            {
                if (string.IsNullOrEmpty(Username) && string.IsNullOrEmpty(Password))
                {
                    return;
                }

                LoginDTO login = new(email: Username, password: Password);

                var result = await RestService.LoginRequest(login);

                string message = "";
                bool succes = result.StatusCode == 200;

                if (succes)
                {
                    message = "Login feito";
                    NavigationService.Login();
                }
                else
                {
                    message = "Falha ao logar";
                }

                await CustomSnackbar.Display(message, !succes);
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.InnerException);
            }

            IsBusy = false;
        }

        private async Task NavigateToRegister()
        {
            await NavigationService.NavigateToRegisterPage();
        }

        #endregion
    }
}
