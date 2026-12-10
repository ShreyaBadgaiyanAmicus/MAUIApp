
using InspectorManagementApplication.Services;
using InspectorManagementApplication.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication;

public partial class AppShell : Shell
{
    private const string LastSelectedTabKey = "LastSelectedTab";

    private readonly IServiceProvider _serviceProvider;
    private readonly AuthSessionService _authSessionService;
    private readonly ILogger<AppShell> _logger;

    private CancellationTokenSource? _expiryCancellation;
    private bool _redirectingToLogin;

    public AppShell(
        IServiceProvider serviceProvider,
        AuthSessionService authSessionService,
        ILogger<AppShell> logger)
    {
        InitializeComponent();

        _serviceProvider = serviceProvider;
        _authSessionService = authSessionService;
        _logger = logger;

        // Resolve main tab pages through dependency injection.
        DashboardShellContent.ContentTemplate =
            new DataTemplate(() =>
                serviceProvider.GetRequiredService<DashboardPage>());

        InspectionShellContent.ContentTemplate =
            new DataTemplate(() =>
                serviceProvider.GetRequiredService<InspectionListPage>());

        ProfileShellContent.ContentTemplate =
            new DataTemplate(() =>
                serviceProvider.GetRequiredService<InspectorProfilePage>());

        // Register navigation routes.
        Routing.RegisterRoute(
            nameof(InspectionDetailPage),
            typeof(InspectionDetailPage));

        Routing.RegisterRoute(
            nameof(AboutPage),
            typeof(AboutPage));

        // Hidden Diagnostics route. No visible tab is created.
        Routing.RegisterRoute(
            nameof(DiagnosticsPage),
            typeof(DiagnosticsPage));

        // Block Shell routes unless a valid session exists.
        Navigating += OnShellNavigating;
        _authSessionService.SessionChanged += OnSessionChanged;

        ScheduleSessionExpiryRedirect();

        // Save tab changes whenever navigation occurs.
        Navigated += OnShellNavigated;

        // Restore the previously selected tab after Shell loads.
        Loaded += OnShellLoaded;

        _logger.LogInformation(
            "Application Shell initialized.");
    }

    private void OnShellNavigating(
        object? sender,
        ShellNavigatingEventArgs e)
    {
        if (_authSessionService.HasValidSession)
        {
            _redirectingToLogin = false;
            return;
        }

        _logger.LogWarning(
            "Navigation blocked because the session is invalid.");

        e.Cancel();
        RedirectToLogin();
    }

    private void OnSessionChanged(
        object? sender,
        EventArgs e)
    {
        _redirectingToLogin =
            !_authSessionService.HasValidSession;

        ScheduleSessionExpiryRedirect();
    }

    private void ScheduleSessionExpiryRedirect()
    {
        _expiryCancellation?.Cancel();
        _expiryCancellation?.Dispose();
        _expiryCancellation = null;

        if (!_authSessionService.HasValidSession ||
            !_authSessionService.ExpiresAtUtc.HasValue)
        {
            return;
        }

        _expiryCancellation = new CancellationTokenSource();

        _ = RedirectWhenSessionExpiresAsync(
            _expiryCancellation.Token);
    }

    private async Task RedirectWhenSessionExpiresAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            while (_authSessionService.HasValidSession &&
                   _authSessionService.ExpiresAtUtc is DateTimeOffset expiry)
            {
                TimeSpan remaining =
                    expiry - DateTimeOffset.UtcNow;

                if (remaining > TimeSpan.Zero)
                {
                    await Task.Delay(
                        remaining,
                        cancellationToken);
                }

                if (!_authSessionService.HasValidSession)
                {
                    await MainThread.InvokeOnMainThreadAsync(
                        RedirectToLogin);

                    return;
                }
            }
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogDebug(
                "Session expiry monitoring was cancelled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Session expiry monitoring failed.");
        }
    }

    private void RedirectToLogin()
    {
        if (_redirectingToLogin)
            return;

        _redirectingToLogin = true;

        try
        {
            _authSessionService.ClearToken();

            _logger.LogInformation(
                "Session cleared. Redirecting to login.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Could not clear the expired session.");
        }

        Window? window =
            Application.Current?.Windows.FirstOrDefault();

        if (window != null)
        {
            window.Page =
                _serviceProvider.GetRequiredService<LoginPage>();
        }
    }

    private async void OnShellLoaded(
        object? sender,
        EventArgs e)
    {
        Loaded -= OnShellLoaded;

        await RestoreLastSelectedTabAsync();
    }

    private async Task RestoreLastSelectedTabAsync()
    {
        string lastSelectedTab =
            Preferences.Default.Get(
                LastSelectedTabKey,
                "DashboardPage");

        // Validate the saved route.
        if (lastSelectedTab != "DashboardPage" &&
            lastSelectedTab != "InspectionListPage" &&
            lastSelectedTab != "ProfilePage")
        {
            lastSelectedTab = "DashboardPage";
        }

        try
        {
            await GoToAsync($"//{lastSelectedTab}");

            _logger.LogInformation(
                "Restored previously selected tab: {SelectedTab}",
                lastSelectedTab);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to restore the selected tab.");

            try
            {
                await GoToAsync("//DashboardPage");
            }
            catch (Exception fallbackException)
            {
                _logger.LogError(
                    fallbackException,
                    "Fallback navigation to Dashboard failed.");
            }
        }
    }

    private void OnShellNavigated(
        object? sender,
        ShellNavigatedEventArgs e)
    {
        string currentRoute =
            e.Current.Location.OriginalString;

        string[] routeSegments =
            currentRoute.Split(
                '/',
                StringSplitOptions.RemoveEmptyEntries);

        if (routeSegments.Length == 0)
            return;

        string selectedRoute =
            routeSegments[^1].Split('?')[0];

        if (selectedRoute == "DashboardPage" ||
            selectedRoute == "InspectionListPage" ||
            selectedRoute == "ProfilePage")
        {
            Preferences.Default.Set(
                LastSelectedTabKey,
                selectedRoute);
        }
    }
}
