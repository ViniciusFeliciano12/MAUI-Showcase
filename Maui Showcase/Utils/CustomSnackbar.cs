using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace Maui_Showcase.Utils
{
    public class CustomSnackbar
    {
        public static async Task Display(string text, bool isError = false)
        {
            CancellationTokenSource cancellationTokenSource = new();

            var snackbarOptions = new SnackbarOptions
            {
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.Black,
                CornerRadius = new CornerRadius(10),
                Font = Microsoft.Maui.Font.SystemFontOfSize(14),
                BackgroundColor = isError ? Colors.Red : Colors.Green,
                ActionButtonFont = Microsoft.Maui.Font.SystemFontOfSize(14),
            };

            TimeSpan duration = TimeSpan.FromSeconds(3);

            var snackbar = Snackbar.Make(text, null, "OK", duration, snackbarOptions);

            await snackbar.Show(cancellationTokenSource.Token);
        }
    }
}
