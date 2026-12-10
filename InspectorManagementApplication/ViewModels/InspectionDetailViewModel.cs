
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using InspectorManagementApplication.Commands;
using InspectorManagementApplication.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace InspectorManagementApplication.ViewModels;

public class InspectionDetailViewModel : BaseViewModel
{
    private readonly IInspectionRepository _repository;
    private readonly InspectionSyncService? _syncService;
    private readonly ILogger<InspectionDetailViewModel> _logger;

    private Inspection? _inspection;
    private InspectionNote? _editingNote;
    private string _newNote = string.Empty;
    private bool _isEditingNotes;

    public Inspection? Inspection
    {
        get => _inspection;
        set
        {
            if (SetProperty(ref _inspection, value))
                OnPropertyChanged(nameof(HasInspectionPhoto));
        }
    }

    public bool HasInspectionPhoto =>
        !string.IsNullOrWhiteSpace(Inspection?.PhotoPath) &&
        File.Exists(Inspection.PhotoPath);

    public ObservableCollection<InspectionNote> Notes { get; } = new();

    public string NewNote
    {
        get => _newNote;
        set => SetProperty(ref _newNote, value);
    }

    public bool HasNotes => Notes.Count > 0;

    public bool IsEditingNotes
    {
        get => _isEditingNotes;
        set => SetProperty(ref _isEditingNotes, value);
    }

    public string SaveNoteButtonText =>
        _editingNote == null ? "Save Note" : "Update Note";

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
        InspectionSyncService syncService,
        ILogger<InspectionDetailViewModel>? logger = null)
    {
        _repository = repository;
        _syncService = syncService;
        _logger = logger ?? NullLogger<InspectionDetailViewModel>.Instance;
        Notes.CollectionChanged += OnNotesCollectionChanged;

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
        _logger = NullLogger<InspectionDetailViewModel>.Instance;
        Notes.CollectionChanged += OnNotesCollectionChanged;

        StartEditingNotesCommand =
            new AsyncRelayCommand(StartEditingNotesAsync);

        SaveNotesCommand =
            new AsyncRelayCommand(SaveNotesAsync);

        CancelEditingNotesCommand =
            new AsyncRelayCommand(CancelEditingNotesAsync);

        DeleteNotesCommand =
            new AsyncRelayCommand(DeleteNotesAsync);
    }

    // Load the selected inspection and its notes from SQLite.
    public async Task LoadInspectionAsync(int inspectionId)
    {
        Inspection = await _repository.GetByIdAsync(inspectionId);
        Notes.Clear();

        if (Inspection != null)
        {
            List<InspectionNote> notes =
                await _repository.GetNotesAsync(Inspection.Id);

            foreach (InspectionNote note in notes)
            {
                Notes.Add(note);
            }
        }

        NewNote = string.Empty;
        IsEditingNotes = false;
    }

    private Task StartEditingNotesAsync()
    {
        if (Inspection == null)
            return Task.CompletedTask;

        _editingNote = null;
        OnPropertyChanged(nameof(SaveNoteButtonText));
        NewNote = string.Empty;
        IsEditingNotes = true;
        return Task.CompletedTask;
    }

    public void StartEditingNote(InspectionNote note)
    {
        if (Inspection == null || !Notes.Contains(note))
            return;

        _editingNote = note;
        OnPropertyChanged(nameof(SaveNoteButtonText));
        NewNote = note.Text;
        IsEditingNotes = true;
    }

    private async Task SaveNotesAsync()
    {
        if (Inspection == null || string.IsNullOrWhiteSpace(NewNote))
            return;

        if (_editingNote == null)
        {
            InspectionNote note = new()
            {
                InspectionId = Inspection.Id,
                Text = NewNote.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddNoteAsync(note);
            Notes.Add(note);
        }
        else
        {
            int noteIndex = Notes.IndexOf(_editingNote);
            _editingNote.Text = NewNote.Trim();
            await _repository.UpdateNoteAsync(_editingNote);
            Notes[noteIndex] = new InspectionNote
            {
                Id = _editingNote.Id,
                InspectionId = _editingNote.InspectionId,
                Text = _editingNote.Text,
                CreatedAt = _editingNote.CreatedAt
            };
        }

        Inspection.Notes = FormatNotesForLegacyApi();
        Inspection.PendingSync = true;
        await _repository.UpdateAsync(Inspection);

        _editingNote = null;
        OnPropertyChanged(nameof(SaveNoteButtonText));
        NewNote = string.Empty;
        IsEditingNotes = false;
        NotesSaved?.Invoke();
        _ = SyncPendingSafelyAsync();
    }

    private Task CancelEditingNotesAsync()
    {
        _editingNote = null;
        OnPropertyChanged(nameof(SaveNoteButtonText));
        NewNote = string.Empty;
        IsEditingNotes = false;
        return Task.CompletedTask;
    }

    private Task DeleteNotesAsync()
    {
        DeleteRequested?.Invoke();
        return Task.CompletedTask;
    }

    public async Task ConfirmDeleteNotesAsync()
    {
        if (Inspection == null)
            return;

        await _repository.DeleteNotesAsync(Inspection.Id);
        Notes.Clear();
        Inspection.Notes = string.Empty;
        Inspection.PendingSync = true;
        await _repository.UpdateAsync(Inspection);

        IsEditingNotes = false;
        NotesDeleted?.Invoke();
        _ = SyncPendingSafelyAsync();
    }

    public async Task DeleteNoteAsync(InspectionNote note)
    {
        if (Inspection == null || !Notes.Contains(note))
            return;

        await _repository.DeleteNoteAsync(note.Id);
        Notes.Remove(note);
        Inspection.Notes = FormatNotesForLegacyApi();
        Inspection.PendingSync = true;
        await _repository.UpdateAsync(Inspection);
        _ = SyncPendingSafelyAsync();
    }

    private string FormatNotesForLegacyApi() =>
        string.Join(Environment.NewLine, Notes.Select(note => note.Text));

    private void OnNotesCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(HasNotes));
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
            _logger.LogError(
                ex,
                "Inspection synchronization failed.");
        }
    }
}
