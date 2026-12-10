
using InspectorManagementApplication.Services;
using InspectorManagementApplication.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;
    private readonly AuthSessionService _authSessionService;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DashboardPage> _logger;

    public DashboardPage(
        DashboardViewModel viewModel,
        AuthSessionService authSessionService,
        IServiceProvider serviceProvider,
        ILogger<DashboardPage> logger)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _authSessionService = authSessionService;
        _serviceProvider = serviceProvider;
        _logger = logger;

        BindingContext = _viewModel;
    }

    // Load dashboard statistics whenever the page appears.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadDashboardAsync();
    }

    // Clear the authentication session and return to LoginPage.
    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        bool confirmLogout = await DisplayAlert(
            "Logout",
            "Are you sure you want to log out?",
            "Logout",
            "Cancel");

        if (!confirmLogout)
            return;

        try
        {
            _authSessionService.ClearToken();

            LoginPage loginPage =
                _serviceProvider.GetRequiredService<LoginPage>();

            Window? window = Application.Current?.Windows.FirstOrDefault();

            if (window == null)
            {
                await DisplayAlert(
                    "Error",
                    "Unable to return to the login page.",
                    "OK");

                return;
            }

            // Replace the Shell entirely to prevent returning to Dashboard.
            window.Page = loginPage;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Logout failed.");

            await DisplayAlert(
                "Logout Failed",
                "Unable to log out. Please try again.",
                "OK");
        }
    }

    // Navigate to the Inspections tab.
    private async void OnShowAllClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//InspectionListPage");
    }
}
