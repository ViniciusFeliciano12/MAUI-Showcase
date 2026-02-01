using CommunityToolkit.Mvvm.Input;
using Maui_Showcase.Services.Interfaces;
using System.Windows.Input;
using Maui_Showcase.MVVM.Model;
using System.Diagnostics;
using Maui_Showcase.Utils;

namespace Maui_Showcase.MVVM.ViewModel.External
{
    public partial class RegisterViewModel : BaseViewModel
    {

        #region Interface

        public IRestService RestService { get; set; }
        public ICommand RegisterCommand { get; set; }
        public ICommand ChangePasswordVisibility { get; set; }
        public ICommand ChangeConfirmPasswordVisibility { get; set; }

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

        private string _confirmPassword = "";
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged(nameof(ConfirmPassword));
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

        private bool _confirmPasswordNotVisible = true;
        public bool ConfirmPasswordNotVisible
        {
            get => _confirmPasswordNotVisible;
            set
            {
                _confirmPasswordNotVisible = value;
                OnPropertyChanged(nameof(ConfirmPasswordNotVisible));
            }
        }

        #endregion

        public RegisterViewModel(INavigationService navigation, IRestService rest) : base(navigation)
        {
            RestService = rest;
            RegisterCommand = new AsyncRelayCommand(Register);

            ChangePasswordVisibility = new Command(item => PasswordNotVisible = !PasswordNotVisible);
            ChangeConfirmPasswordVisibility = new Command(item => ConfirmPasswordNotVisible = !ConfirmPasswordNotVisible);
        }

        private async Task Register()
        {
            IsBusy = true;

            try
            {
                if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(ConfirmPassword))
                {
                    return;
                }

                var registerDTO = new RegisterDTO(email: Username, password: Password, confirm: ConfirmPassword);

                var result = await RestService.RegisterRequest(registerDTO);

                string message = "";
                bool success = result.StatusCode == 200;

                if (success)
                {
                    message = "Registrado com sucesso";
                    await NavigationService.NavigateBack();
                }
                else
                {
                    message = "Falha ao registrar";
                }

                await CustomSnackbar.Display(message, !success);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.InnerException);
            }

            IsBusy = false;
        }
    }
}
