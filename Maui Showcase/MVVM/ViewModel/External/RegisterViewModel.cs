using CommunityToolkit.Mvvm.Input;
using Maui_Showcase.Services.Interfaces;
using System.Windows.Input;
using Maui_Showcase.MVVM.Model;
using System.Diagnostics;
using CommunityToolkit.Maui.Alerts;
using Maui_Showcase.Utils;

namespace Maui_Showcase.MVVM.ViewModel.External
{
    public partial class RegisterViewModel : BaseViewModel
    {

        #region Interface

        public IRestService RestService { get; set; }
        public ICommand RegisterCommand { get; set; }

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

        #endregion

        public RegisterViewModel(INavigationService navigation, IRestService rest) : base(navigation)
        {
            RestService = rest;
            RegisterCommand = new AsyncRelayCommand(Register);
        }

        private async Task Register()
        {
            try
            {
                if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(ConfirmPassword))
                {
                    return;
                }

                var registerDTO = new RegisterDTO(email: Username, password: Password, confirm: ConfirmPassword);

                var result = await RestService.RegisterRequest(registerDTO);

                string message = "";
                bool succes = result.StatusCode == 200;

                if (succes)
                {
                    message = "Registrado com sucesso";
                    await NavigationService.NavigateBack();
                }
                else
                {
                    message = "Falha ao registrar";
                }

                await CustomSnackbar.Display(message, !succes);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.InnerException);
            }
        }
    }
}
