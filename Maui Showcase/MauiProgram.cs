using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Maui_Showcase
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitCore();

            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt");

            Register.LoadFonts(builder);
            Register.RegisterServices(builder);
            Register.RegisterRoutesAndPageServices(builder);

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
