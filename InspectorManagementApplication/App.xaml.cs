
using InspectorManagementApplication.Services;
using InspectorManagementApplication.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AuthSessionService _authSessionService;
    private readonly ILogger<App> _logger;

    private bool _isInitializing;

    public App(
        IServiceProvider serviceProvider,
        AuthSessionService authSessionService,
        ILogger<App> logger)
    {
        InitializeComponent();

        _serviceProvider = serviceProvider;
        _authSessionService = authSessionService;
        _logger = logger;

        AppDomain.CurrentDomain.UnhandledException +=
            OnUnhandledException;

        TaskScheduler.UnobservedTaskException +=
            OnUnobservedTaskException;

        _logger.LogInformation("Application initialized.");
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
            _logger.LogDebug("Lifecycle event: Activated");

        window.Deactivated += (_, _) =>
            _logger.LogDebug("Lifecycle event: Deactivated");

        window.Stopped += (_, _) =>
            _logger.LogDebug("Lifecycle event: Stopped");

        window.Resumed += OnWindowResumed;

        window.Destroying += (_, _) =>
            _logger.LogDebug("Lifecycle event: Destroying");

        return window;
    }

    private void OnUnhandledException(
        object sender,
        UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
        {
            _logger.LogCritical(
                exception,
                "Unhandled application exception. Is terminating: {IsTerminating}",
                e.IsTerminating);
        }
        else
        {
            _logger.LogCritical(
                "Unhandled non-Exception object. Is terminating: {IsTerminating}",
                e.IsTerminating);
        }

        if (!e.IsTerminating)
        {
            ShowFriendlyErrorPage();
        }
    }

    private void OnUnobservedTaskException(
        object? sender,
        UnobservedTaskExceptionEventArgs e)
    {
        _logger.LogError(
            e.Exception,
            "Unobserved task exception detected.");

        e.SetObserved();
        ShowFriendlyErrorPage();
    }

    private void ShowFriendlyErrorPage()
    {
        try
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (Application.Current?.Windows.FirstOrDefault()
                    is Window window)
                {
                    window.Page =
                        _serviceProvider.GetRequiredService<ErrorPage>();
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogCritical(
                ex,
                "Could not display the friendly error page.");
        }
    }

    private async void OnWindowResumed(
        object? sender,
        EventArgs e)
    {
        _logger.LogDebug("Lifecycle event: Resumed");

        if (sender is not Window window ||
            window.Page is not AppShell)
        {
            return;
        }

        try
        {
            if (await _authSessionService.GetValidTokenAsync() == null)
            {
                window.Page =
                    _serviceProvider.GetRequiredService<LoginPage>();

                _logger.LogInformation(
                    "Session expired. Login page displayed.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Session validation failed while resuming.");

            try
            {
                _authSessionService.ClearToken();

                window.Page =
                    _serviceProvider.GetRequiredService<LoginPage>();
            }
            catch (Exception fallbackException)
            {
                _logger.LogCritical(
                    fallbackException,
                    "Could not recover from session validation failure.");

                window.Page =
                    _serviceProvider.GetRequiredService<ErrorPage>();
            }
        }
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
                await _authSessionService.GetValidTokenAsync();

            Page initialPage =
                token != null
                    ? _serviceProvider.GetRequiredService<AppShell>()
                    : _serviceProvider.GetRequiredService<LoginPage>();

            window.Page = initialPage;

            _logger.LogInformation(
                "Application startup completed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Application initialization failed.");

            window.Page =
                _serviceProvider.GetRequiredService<ErrorPage>();
        }
    }
}
