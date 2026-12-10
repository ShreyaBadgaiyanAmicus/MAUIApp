
using InspectorManagementApplication.Services;
using InspectorManagementApplication.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication.Views;

public partial class ErrorPage : ContentPage
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ErrorPage> _logger;

    public ErrorPage(
        IServiceProvider serviceProvider,
        ILogger<ErrorPage> logger)
    {
        InitializeComponent();

        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    private async void OnReturnToLoginClicked(
        object? sender,
        EventArgs e)
    {
        try
        {
            Page loginPage =
                _serviceProvider.GetRequiredService<LoginPage>();

            if (Application.Current?.Windows.FirstOrDefault()
                is Window window)
            {
                window.Page = loginPage;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Could not navigate from the error page to login.");

            await DisplayAlert(
                "Error",
                "Unable to return to login. Please restart the application.",
                "OK");
        }
    }
}
