
namespace InspectorManagementApplication.Views;

public partial class DiagnosticsPage : ContentPage
{
    private readonly string _logFilePath;

    public DiagnosticsPage()
    {
        InitializeComponent();

        _logFilePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "application.log");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadLogsAsync();
    }

    private async void OnRefreshLogsClicked(
        object? sender,
        EventArgs e)
    {
        await LoadLogsAsync();
    }

    private async Task LoadLogsAsync()
    {
        try
        {
            if (!File.Exists(_logFilePath))
            {
                LogsCollectionView.ItemsSource =
                    Array.Empty<string>();

                return;
            }

            string[] lines = await File.ReadAllLinesAsync(
                _logFilePath);

            // Show the most recent 300 log entries.
            string[] recentLines = lines
                .TakeLast(300)
                .Reverse()
                .ToArray();

            LogsCollectionView.ItemsSource = recentLines;
        }
        catch (Exception)
        {
            LogsCollectionView.ItemsSource =
                new[]
                {
                    "Unable to load diagnostic logs."
                };
        }
    }
}
