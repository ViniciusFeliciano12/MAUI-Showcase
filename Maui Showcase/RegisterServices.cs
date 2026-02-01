using Maui_Showcase.MVVM.View.External;
using Maui_Showcase.MVVM.ViewModel.External;
using Maui_Showcase.Services;
using Maui_Showcase.Services.Interfaces;

namespace Maui_Showcase
{
    public class Register
    {
        public static void RegisterRoutesAndPageServices(MauiAppBuilder builder)
        {
            builder.Services.AddTransient<LoginViewModel>();

            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            builder.Services.AddTransient<RegisterViewModel>();
        }

        public static void RegisterServices(MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<IRestService, RestService>();
            builder.Services.AddSingleton<INavigationService, NavigationService>();
        }

        public static void LoadFonts(MauiAppBuilder builder)
        {
            builder.ConfigureFonts(fonts =>
            {
                fonts.AddFont("Font Awesome 7 Free-Solid-900.otf", "FontAwesomeSolid");
                fonts.AddFont("Font Awesome 7 Free-Regular-400.otf", "FontAwesomeRegular");
                fonts.AddFont("Font Awesome 7 Brands-Regular-400.otf", "FontAwesomeBrands");
            });
        }
    }
}
