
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

    // Subscribe to sync events and reload local data whenever the page appears.
    protected override void OnAppearing()
    {
        base.OnAppearing();

        ViewModel.SubscribeToSyncEventsAgain();

        ViewModel.LoadInspectionsCommand.Execute(null);
    }

    // Unsubscribe while the page is hidden to avoid unnecessary event handling.
    protected override void OnDisappearing()
    {
        ViewModel.UnsubscribeFromSyncEvents();

        base.OnDisappearing();
    }

    // CollectionView selection handler.
    private async void OnInspectionSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        var selectedInspection =
            e.CurrentSelection.FirstOrDefault() as Inspection;

        if (selectedInspection == null)
            return;

        ViewModel.SelectedInspection = selectedInspection;

        await NavigateToDetails(selectedInspection);
    }

    // ListView tap handler.
    private async void OnInspectionTapped(
        object? sender,
        TappedEventArgs e)
    {
        if (sender is not BindableObject bindable ||
            bindable.BindingContext is not Inspection selectedInspection)
        {
            return;
        }

        ViewModel.SelectedInspection = selectedInspection;

        await NavigateToDetails(selectedInspection);
    }

    // Navigate to inspection details.
    private async Task NavigateToDetails(Inspection inspection)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(InspectionDetailPage)}?inspectionId={inspection.Id}");
    }

    // Open New Inspection as a modal using dependency injection.
    private async void OnNewInspectionClicked(
        object? sender,
        EventArgs e)
    {
        NewInspectionPage newInspectionPage =
            _serviceProvider.GetRequiredService<NewInspectionPage>();

        await Navigation.PushModalAsync(newInspectionPage);
    }
}
