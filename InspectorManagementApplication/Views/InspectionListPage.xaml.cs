
using InspectorManagementApplication.Models;
using InspectorManagementApplication.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace InspectorManagementApplication.Views;

public partial class InspectionListPage : ContentPage
{
    private readonly IServiceProvider _serviceProvider;

    public InspectionListViewModel ViewModel { get; }

    public InspectionListPage(
        InspectionListViewModel viewModel,
        IServiceProvider serviceProvider)
    {
        InitializeComponent();

        ViewModel = viewModel;
        _serviceProvider = serviceProvider;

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
}
