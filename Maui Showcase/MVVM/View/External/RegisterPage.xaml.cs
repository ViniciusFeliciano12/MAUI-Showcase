using Maui_Showcase.MVVM.ViewModel.External;

namespace Maui_Showcase.MVVM.View.External;

public partial class RegisterPage : ContentPage
{
	public RegisterPage(RegisterViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}