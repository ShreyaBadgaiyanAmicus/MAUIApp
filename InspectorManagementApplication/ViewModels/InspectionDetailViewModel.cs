
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using InspectorManagementApplication.Commands;
using InspectorManagementApplication.Services;

namespace InspectorManagementApplication.ViewModels;

public class InspectionDetailViewModel : BaseViewModel
{
    private readonly IInspectionRepository _repository;
    private readonly InspectionSyncService? _syncService;

    private Inspection? _inspection;
    private string _originalNotes = string.Empty;
    private string _notes = string.Empty;
    private bool _isEditingNotes;

    public Inspection? Inspection
    {
        get => _inspection;
        set
        {
            if (SetProperty(ref _inspection, value))
            {
                Notes = value?.Notes ?? string.Empty;
                OnPropertyChanged(nameof(HasNotes));
            }
        }
    }

    public string Notes
    {
        get => _notes;
        set
        {
            if (SetProperty(ref _notes, value))
            {
                if (Inspection != null)
                {
                    Inspection.Notes = value;
                }

                OnPropertyChanged(nameof(HasNotes));
            }
        }
    }

    public bool HasNotes =>
        !string.IsNullOrWhiteSpace(Notes);

    public bool IsEditingNotes
    {
        get => _isEditingNotes;
        set => SetProperty(ref _isEditingNotes, value);
    }

    public AsyncRelayCommand StartEditingNotesCommand { get; }
    public AsyncRelayCommand SaveNotesCommand { get; }
    public AsyncRelayCommand CancelEditingNotesCommand { get; }
    public AsyncRelayCommand DeleteNotesCommand { get; }

    public event Action? NotesSaved;
    public event Action? NotesDeleted;
    public event Action? DeleteRequested;

    // Constructor used by dependency injection.
    public InspectionDetailViewModel(
        IInspectionRepository repository,
        InspectionSyncService syncService)
    {
        _repository = repository;
        _syncService = syncService;

        StartEditingNotesCommand =
            new AsyncRelayCommand(StartEditingNotesAsync);

        SaveNotesCommand =
            new AsyncRelayCommand(SaveNotesAsync);

        CancelEditingNotesCommand =
            new AsyncRelayCommand(CancelEditingNotesAsync);

        DeleteNotesCommand =
            new AsyncRelayCommand(DeleteNotesAsync);
    }

    // Compatibility constructor for repository-only usage and tests.
    public InspectionDetailViewModel(IInspectionRepository repository)
    {
        _repository = repository;
        _syncService = null;

        StartEditingNotesCommand =
            new AsyncRelayCommand(StartEditingNotesAsync);

        SaveNotesCommand =
            new AsyncRelayCommand(SaveNotesAsync);

        CancelEditingNotesCommand =
            new AsyncRelayCommand(CancelEditingNotesAsync);

        DeleteNotesCommand =
            new AsyncRelayCommand(DeleteNotesAsync);
    }

    // Load the selected inspection from SQLite.
    public async Task LoadInspectionAsync(int inspectionId)
    {
        Inspection = await _repository.GetByIdAsync(inspectionId);

        _originalNotes = Inspection?.Notes ?? string.Empty;

        IsEditingNotes = false;
    }
    // Start adding or editing notes.
    private Task StartEditingNotesAsync()
    {
        if (Inspection == null)
        {
            return Task.CompletedTask;
        }

        _originalNotes = Notes;
        IsEditingNotes = true;

        return Task.CompletedTask;
    }

    // Save notes locally and mark the inspection for synchronization.
    private async Task SaveNotesAsync()
    {
        if (Inspection == null)
        {
            return;
        }

        Inspection.Notes = Notes;
        Inspection.PendingSync = true;

        // Save locally before attempting API synchronization.
        await _repository.UpdateAsync(Inspection);

        IsEditingNotes = false;

        NotesSaved?.Invoke();

        // Attempt synchronization in the background.
        _ = SyncPendingSafelyAsync();
    }

    // Cancel editing and restore original notes.
    private Task CancelEditingNotesAsync()
    {
        Notes = _originalNotes;

        IsEditingNotes = false;

        return Task.CompletedTask;
    }

    // Request confirmation before deleting.
    private Task DeleteNotesAsync()
    {
        DeleteRequested?.Invoke();

        return Task.CompletedTask;
    }

    // Delete notes locally and mark the inspection for synchronization.
    public async Task ConfirmDeleteNotesAsync()
    {
        if (Inspection == null)
        {
            return;
        }

        Notes = string.Empty;
        Inspection.Notes = string.Empty;
        Inspection.PendingSync = true;

        // Save the deletion locally first.
        await _repository.UpdateAsync(Inspection);

        IsEditingNotes = false;

        NotesDeleted?.Invoke();

        // Attempt synchronization in the background.
        _ = SyncPendingSafelyAsync();
    }

    // Attempt synchronization without interrupting local operations.
    private async Task SyncPendingSafelyAsync()
    {
        if (_syncService == null)
        {
            return;
        }

        try
        {
            await _syncService.SyncPendingAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Inspection synchronization failed: {ex.Message}");
        }
    }
}
