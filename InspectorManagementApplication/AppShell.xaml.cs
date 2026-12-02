
using InspectorManagementApplication.Views;
using Microsoft.Extensions.DependencyInjection;

namespace InspectorManagementApplication;

public partial class AppShell : Shell
{
    private const string LastSelectedTabKey = "LastSelectedTab";

    public AppShell(IServiceProvider serviceProvider)
    {
        InitializeComponent();

        // Resolve all main tab pages through dependency injection.
        DashboardShellContent.ContentTemplate =
            new DataTemplate(() =>
                serviceProvider.GetRequiredService<DashboardPage>());

        InspectionShellContent.ContentTemplate =
            new DataTemplate(() =>
                serviceProvider.GetRequiredService<InspectionListPage>());

        ProfileShellContent.ContentTemplate =
            new DataTemplate(() =>
                serviceProvider.GetRequiredService<InspectorProfilePage>());

 

        Routing.RegisterRoute(
            nameof(InspectionDetailPage),
            typeof(InspectionDetailPage));

        // Save tab changes whenever navigation occurs.
        Navigated += OnShellNavigated;

        // Restore the previously selected tab after Shell loads.
        Loaded += OnShellLoaded;
    }

    private async void OnShellLoaded(object? sender, EventArgs e)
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
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Failed to restore selected tab: {ex.Message}");

            try
            {
                await GoToAsync("//DashboardPage");
            }
            catch (Exception fallbackException)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Fallback navigation failed: {fallbackException.Message}");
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
