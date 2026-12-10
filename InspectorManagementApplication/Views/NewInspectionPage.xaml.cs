
using InspectorManagementApplication.Services;
using InspectorManagementApplication.ViewModels;

namespace InspectorManagementApplication.Views;

public partial class NewInspectionPage : ContentPage
{
    private readonly NewInspectionViewModel _viewModel;
    private readonly ISubmitFeedbackService _submitFeedbackService;
    private bool _isClosing;

    public event EventHandler? FormClosed;

    public NewInspectionPage(
        NewInspectionViewModel viewModel,
        ISubmitFeedbackService submitFeedbackService)
    {
        InitializeComponent();

        // Receive dependencies through dependency injection.
        _viewModel = viewModel;
        _submitFeedbackService = submitFeedbackService;
        BindingContext = _viewModel;

        // Subscribe to ViewModel events.
        _viewModel.InspectionSaved += OnInspectionSaved;
        _viewModel.CancelRequested += OnCancelRequested;
    }

    public Task LoadForEditAsync(int inspectionId) =>
        _viewModel.LoadForEditAsync(inspectionId);

    private async void OnInspectionSaved()
    {
        _submitFeedbackService.PerformSuccessFeedback();
        await CloseModalAsync();
    }

    private async void OnCancelRequested()
    {
        if (_viewModel.HasChanges)
        {
            bool discard = await DisplayAlertAsync(
                "Discard Changes?",
                "You have entered inspection details. Are you sure you want to discard them?",
                "Discard",
                "Keep Editing");

            if (!discard)
                return;
        }

        await _viewModel.DiscardStagedPhotosAsync();
        await CloseModalAsync();
    }

    private async Task CloseModalAsync()
    {
        if (_isClosing)
            return;

        _isClosing = true;

        // Unsubscribe before closing so a retained page cannot keep this handler alive.
        _viewModel.InspectionSaved -= OnInspectionSaved;
        _viewModel.CancelRequested -= OnCancelRequested;

        await Navigation.PopModalAsync();
        FormClosed?.Invoke(this, EventArgs.Empty);
    }
}
