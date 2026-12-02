
using InspectorManagementApplication.ViewModels;

namespace InspectorManagementApplication.Views;

public partial class NewInspectionPage : ContentPage
{
    private readonly NewInspectionViewModel _viewModel;

    public NewInspectionPage(NewInspectionViewModel viewModel)
    {
        InitializeComponent();

        // Receive the ViewModel through dependency injection.
        _viewModel = viewModel;
        BindingContext = _viewModel;

        // Subscribe to ViewModel events.
        _viewModel.InspectionSaved += OnInspectionSaved;
        _viewModel.CancelRequested += OnCancelRequested;
    }

    private async void OnInspectionSaved()
    {
        await CloseModalAsync();
    }

    private async void OnCancelRequested()
    {
        if (_viewModel.HasChanges)
        {
            bool discard = await DisplayAlert(
                "Discard Changes?",
                "You have entered inspection details. Are you sure you want to discard them?",
                "Discard",
                "Keep Editing");

            if (!discard)
                return;
        }

        await CloseModalAsync();
    }

    private async Task CloseModalAsync()
    {
        // Unsubscribe from events before closing the page.
        _viewModel.InspectionSaved -= OnInspectionSaved;
        _viewModel.CancelRequested -= OnCancelRequested;

        await Navigation.PopModalAsync();
    }
}
