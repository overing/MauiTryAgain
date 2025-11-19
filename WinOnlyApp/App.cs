
using CommunityToolkit.Maui.Markup;
using Microsoft.Extensions.Logging;

namespace WinOnlyApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

public partial class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new MainPage()))
        {
            Title = "My MAUI App"
        };
    }
}

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        Content = new VerticalStackLayout
        {
            Spacing = 10,
            Children =
            {
                new Label()
                    .Text("Hello, MAUI!")
                    .Center()
                    .FontSize(24),

                new Button()
                    .Text("Click Me")
                    .BackgroundColor(Colors.Blue)
                    .TextColor(Colors.White)
                    .Invoke(b => b.Clicked += OnButtonClicked)
            }
        }.Padding(20);
    }

    private void OnButtonClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button)
            throw new ArgumentException("Click action only for button", nameof(sender));

        count++;

        if (count == 1)
            button.Text = $"Clicked {count} time";
        else
            button.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(button.Text);
    }
}
