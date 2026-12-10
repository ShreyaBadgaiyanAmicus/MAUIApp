
using InspectorManagementApplication.Models;
using InspectorManagementApplication.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication.Views;

[QueryProperty(nameof(InspectionId), "inspectionId")]
public partial class InspectionDetailPage : ContentPage
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<InspectionDetailPage> _logger;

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

    public InspectionDetailPage(
        IServiceProvider serviceProvider,
        ILogger<InspectionDetailPage> logger)
    {
        InitializeComponent();

        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    private static async Task LoadInspectionAsync(
        InspectionDetailViewModel viewModel,
        int inspectionId)
    {
        await viewModel.LoadInspectionAsync(inspectionId);
    }

    private async void OnEditInspectionClicked(
        object? sender,
        EventArgs e)
    {
        if (_viewModel?.Inspection == null)
            return;

        NewInspectionPage? editPage = null;

        try
        {
            editPage = _serviceProvider
                .GetRequiredService<NewInspectionPage>();

            await editPage.LoadForEditAsync(_viewModel.Inspection.Id);
            editPage.FormClosed += OnEditFormClosed;
            await Navigation.PushModalAsync(editPage);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unable to open inspection editor.");

            if (editPage != null)
                editPage.FormClosed -= OnEditFormClosed;

            await DisplayAlertAsync(
                "Unable to edit inspection",
                "The inspection could not be opened for editing. Please try again.",
                "OK");
        }
    }

    private async void OnEditFormClosed(object? sender, EventArgs e)
    {
        if (sender is NewInspectionPage editPage)
            editPage.FormClosed -= OnEditFormClosed;

        if (_viewModel == null)
            return;

        try
        {
            await _viewModel.LoadInspectionAsync(_inspectionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unable to refresh inspection details after editing.");

            await DisplayAlertAsync(
                "Unable to refresh inspection",
                "The inspection was saved, but its latest details could not be loaded.",
                "OK");
        }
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

    // Ask for confirmation before deleting all notes.
    private async void OnDeleteRequested()
    {
        bool confirm = await DisplayAlert(
            "Delete All Notes",
            "Are you sure you want to delete all notes for this inspection?",
            "Delete",
            "Cancel");

        if (confirm && _viewModel != null)
        {
            await _viewModel.ConfirmDeleteNotesAsync();
        }
    }

    private void OnEditNoteClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: InspectionNote note })
        {
            _viewModel?.StartEditingNote(note);
        }
    }

    private async void OnDeleteNoteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: InspectionNote note } ||
            _viewModel == null)
        {
            return;
        }

        bool confirm = await DisplayAlert(
            "Delete Note",
            "Are you sure you want to delete this note?",
            "Delete",
            "Cancel");

        if (confirm)
        {
            await _viewModel.DeleteNoteAsync(note);
            await DisplayAlert("Success", "Note deleted successfully.", "OK");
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
