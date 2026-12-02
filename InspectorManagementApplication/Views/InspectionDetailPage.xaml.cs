
using InspectorManagementApplication.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace InspectorManagementApplication.Views;

[QueryProperty(nameof(InspectionId), "inspectionId")]
public partial class InspectionDetailPage : ContentPage
{
    private readonly IServiceProvider _serviceProvider;

    private InspectionDetailViewModel? _viewModel;

    private int _inspectionId;

    public int InspectionId
    {
        get => _inspectionId;
        set
        {
            _inspectionId = value;

            _viewModel = _serviceProvider
                .GetRequiredService<InspectionDetailViewModel>();

            BindingContext = _viewModel;

            _ = LoadInspectionAsync(_viewModel, _inspectionId);
        }
    }

    public InspectionDetailPage(IServiceProvider serviceProvider)
    {
        InitializeComponent();

        _serviceProvider = serviceProvider;
    }

    private static async Task LoadInspectionAsync(
        InspectionDetailViewModel viewModel,
        int inspectionId)
    {
        await viewModel.LoadInspectionAsync(inspectionId);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel != null)
        {
            // Prevent duplicate event subscriptions.
            _viewModel.NotesSaved -= OnNotesSaved;
            _viewModel.DeleteRequested -= OnDeleteRequested;
            _viewModel.NotesDeleted -= OnNotesDeleted;

            _viewModel.NotesSaved += OnNotesSaved;
            _viewModel.DeleteRequested += OnDeleteRequested;
            _viewModel.NotesDeleted += OnNotesDeleted;
        }
    }

    // Display a success message after saving notes.
    private async void OnNotesSaved()
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await DisplayAlert(
                "Success",
                "Inspection notes saved successfully.",
                "OK");
        });
    }

    // Ask for confirmation before deleting notes.
    private async void OnDeleteRequested()
    {
        bool confirm = await DisplayAlert(
            "Delete Notes",
            "Are you sure you want to delete these notes?",
            "Delete",
            "Cancel");

        if (confirm && _viewModel != null)
        {
            await _viewModel.ConfirmDeleteNotesAsync();
        }
    }

    // Display a success message after deleting notes.
    private async void OnNotesDeleted()
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await DisplayAlert(
                "Success",
                "Inspection notes deleted successfully.",
                "OK");
        });
    }

    protected override void OnDisappearing()
    {
        if (_viewModel != null)
        {
            _viewModel.NotesSaved -= OnNotesSaved;
            _viewModel.DeleteRequested -= OnDeleteRequested;
            _viewModel.NotesDeleted -= OnNotesDeleted;
        }

        base.OnDisappearing();
    }
}
