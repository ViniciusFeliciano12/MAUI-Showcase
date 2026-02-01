using Maui_Showcase.External;

namespace Maui_Showcase
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell(typeof(LoginPage)));
        }
    }
}