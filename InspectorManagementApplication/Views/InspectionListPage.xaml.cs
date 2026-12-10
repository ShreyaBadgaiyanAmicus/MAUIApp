
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Services;
using InspectorManagementApplication.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication.Views;

public partial class InspectionListPage : ContentPage
{
    private readonly IServiceProvider _serviceProvider;

    public InspectionListViewModel ViewModel { get; }
    private readonly ILogger<InspectionListPage> _logger;

    public InspectionListPage(
        InspectionListViewModel viewModel,
        IServiceProvider serviceProvider,
        ILogger<InspectionListPage> logger)
    {
        InitializeComponent();

#if DEBUG
        PerformanceTestButton.IsVisible = true;
#endif

        ViewModel = viewModel;
        _serviceProvider = serviceProvider;
        _logger = logger;

        BindingContext = ViewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        ViewModel.SubscribeToSyncEventsAgain();

        // Loads local records first and starts a silent API refresh.
        ViewModel.LoadInspectionsCommand.Execute(null);
    }

    protected override void OnDisappearing()
    {
        ViewModel.UnsubscribeFromSyncEvents();

        base.OnDisappearing();
    }

    private async void OnInspectionSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        Inspection? selectedInspection =
            e.CurrentSelection.FirstOrDefault() as Inspection;

        if (selectedInspection == null)
            return;

        ViewModel.SelectedInspection = selectedInspection;

        await NavigateToDetails(selectedInspection);

        // Clear selection so the same item can be selected again.
        if (sender is CollectionView collectionView)
            collectionView.SelectedItem = null;
    }

    private async Task NavigateToDetails(Inspection inspection)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(InspectionDetailPage)}?inspectionId={inspection.Id}");
    }

    private async void OnNewInspectionClicked(
        object? sender,
        EventArgs e)
    {
        NewInspectionPage newInspectionPage =
            _serviceProvider.GetRequiredService<NewInspectionPage>();

        await Navigation.PushModalAsync(newInspectionPage);
    }

    private async void OnGeneratePerformanceDataClicked(
        object? sender,
        EventArgs e)
    {
#if DEBUG
        try
        {
            bool confirmed = await DisplayAlert(
                "Performance Test Data",
                "This will add test inspections to your local database until 500 test records exist. Continue?",
                "Generate",
                "Cancel");

            if (!confirmed)
                return;

            PerformanceTestDataSeeder seeder =
                _serviceProvider.GetRequiredService<PerformanceTestDataSeeder>();

            int insertedCount = await seeder.SeedAsync();

            await DisplayAlert(
                "Performance Test Data",
                insertedCount == 0
                    ? "500 performance test records already exist."
                    : $"{insertedCount} performance test records added successfully.",
                "OK");

            // Reload the list to display the newly inserted records.
            ViewModel.LoadInspectionsCommand.Execute(null);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Could not generate performance test records.");

            await DisplayAlert(
                "Error",
                "Could not generate test records. Please try again.",
                "OK");
        }
#endif
    }
}
