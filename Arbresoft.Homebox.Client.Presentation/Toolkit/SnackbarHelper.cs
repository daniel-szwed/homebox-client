using System.Net.Mime;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace Arbresoft.Homebox.Client.Presentation.Toolkit;

public class SnackbarHelper
{
    public static Task AlertAsync(string text)
    {
        return ShowAsync(
            backgroundColor: Colors.Red,
            textColor: Colors.White,
            text: text,
            actionButtonText: "Ok"
        );
    }

    public static Task SuccessAsync(string text)
    {
        return ShowAsync(
            backgroundColor: Colors.ForestGreen,
            textColor: Colors.White,
            text: text,
            actionButtonText: "Dismiss"
        );
    }
    
    public static async Task ShowAsync(
        Color backgroundColor,
        Color textColor,
        string text,
        string actionButtonText,
        CancellationToken cancellationToken = default)
    {
        var snackbarOptions = new SnackbarOptions
        {
            BackgroundColor = backgroundColor,
            TextColor = textColor,
            ActionButtonTextColor = textColor,
            CornerRadius = new CornerRadius(10),
            CharacterSpacing = 0.5
        };

        TimeSpan duration = TimeSpan.FromSeconds(5);

        var snackbar = Snackbar.Make(text, null, actionButtonText, duration, snackbarOptions);

        await snackbar.Show(cancellationToken);
    }
}