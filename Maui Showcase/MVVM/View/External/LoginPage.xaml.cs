using Maui_Showcase.MVVM.ViewModel.External;

namespace Maui_Showcase.External
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage(LoginViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
