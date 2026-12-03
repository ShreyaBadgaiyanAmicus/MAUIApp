
using System.Diagnostics;
using InspectorManagementApplication.Services;
using InspectorManagementApplication.Views;
using Microsoft.Extensions.DependencyInjection;

namespace InspectorManagementApplication;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AuthSessionService _authSessionService;

    private bool _isInitializing;

    public App(
        IServiceProvider serviceProvider,
        AuthSessionService authSessionService)
    {
        InitializeComponent();

        _serviceProvider = serviceProvider;
        _authSessionService = authSessionService;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        ContentPage loadingPage = new()
        {
            BackgroundColor = (Color)Resources["Gray100"],
            Content = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Spacing = (double)Resources["MediumSpacing"],
                Children =
                {
                    new ActivityIndicator
                    {
                        IsRunning = true,
                        Color = (Color)Resources["Primary"]
                    },
                    new Label
                    {
                        Text = "Checking your session...",
                        TextColor = (Color)Resources["Slate700"]
                    }
                }
            }
        };

        Window window = new(loadingPage);

        window.Created += OnWindowCreated;

        window.Activated += (_, _) =>
            Debug.WriteLine("Lifecycle Event: Activated");

        window.Deactivated += (_, _) =>
            Debug.WriteLine("Lifecycle Event: Deactivated");

        window.Stopped += (_, _) =>
            Debug.WriteLine("Lifecycle Event: Stopped");

        window.Resumed += (_, _) =>
            Debug.WriteLine("Lifecycle Event: Resumed");

        window.Destroying += (_, _) =>
            Debug.WriteLine("Lifecycle Event: Destroying");

        return window;
    }

    private async void OnWindowCreated(
        object? sender,
        EventArgs e)
    {
        if (sender is not Window window || _isInitializing)
            return;

        _isInitializing = true;

        window.Created -= OnWindowCreated;

        await InitializeWindowAsync(window);
    }

    private async Task InitializeWindowAsync(Window window)
    {
        try
        {
            string? token =
                await _authSessionService.GetTokenAsync();

            Page initialPage =
                !string.IsNullOrWhiteSpace(token)
                    ? _serviceProvider.GetRequiredService<AppShell>()
                    : _serviceProvider.GetRequiredService<LoginPage>();

            window.Page = initialPage;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"Application initialization failed: {ex}");

            try
            {
                window.Page =
                    _serviceProvider.GetRequiredService<LoginPage>();
            }
            catch (Exception fallbackException)
            {
                Debug.WriteLine(
                    $"Could not create LoginPage: {fallbackException}");
            }
        }
    }
}
