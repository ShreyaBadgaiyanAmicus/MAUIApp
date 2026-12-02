
using InspectorManagementApplication.Commands;
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using InspectorManagementApplication.Services;

namespace InspectorManagementApplication.ViewModels;

public class NewInspectionViewModel : BaseViewModel
{
    private readonly IInspectionRepository _repository;
    private readonly InspectionSyncService? _syncService;

    private string _title = string.Empty;
    private string _siteName = string.Empty;
    private string _status = string.Empty;
    private string _priority = string.Empty;
    private DateTime _scheduledOn = DateTime.Today;
    private string _inspectorName = string.Empty;
    private string _notes = string.Empty;

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string SiteName
    {
        get => _siteName;
        set => SetProperty(ref _siteName, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public DateTime ScheduledOn
    {
        get => _scheduledOn;
        set => SetProperty(ref _scheduledOn, value);
    }

    public string InspectorName
    {
        get => _inspectorName;
        set => SetProperty(ref _inspectorName, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public bool HasChanges =>
        !string.IsNullOrWhiteSpace(Title) ||
        !string.IsNullOrWhiteSpace(SiteName) ||
        !string.IsNullOrWhiteSpace(Status) ||
        !string.IsNullOrWhiteSpace(Priority) ||
        ScheduledOn != DateTime.Today ||
        !string.IsNullOrWhiteSpace(InspectorName) ||
        !string.IsNullOrWhiteSpace(Notes);

    public event Action? InspectionSaved;
    public event Action? CancelRequested;

    public AsyncRelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    // Constructor used by dependency injection.
    public NewInspectionViewModel(
        IInspectionRepository repository,
        InspectionSyncService syncService)
    {
        _repository = repository;
        _syncService = syncService;

        SaveCommand = new AsyncRelayCommand(SaveAsync);

        CancelCommand = new RelayCommand(
            () => CancelRequested?.Invoke());
    }

    // Compatibility constructor for repository-only callers and tests.
    public NewInspectionViewModel(IInspectionRepository repository)
    {
        _repository = repository;
        _syncService = null;

        SaveCommand = new AsyncRelayCommand(SaveAsync);

        CancelCommand = new RelayCommand(
            () => CancelRequested?.Invoke());
    }

    // Save the inspection locally first.
    private async Task SaveAsync()
    {
        Inspection inspection = CreateInspection();

        // The inspection has not yet been synchronized with the API.
        inspection.PendingSync = true;
        inspection.RemoteId = null;

        // Save immediately to SQLite.
        await _repository.AddAsync(inspection);

        InspectionSaved?.Invoke();

        // Attempt synchronization in the background.
        // If offline, the record remains pending in SQLite.
        _ = SyncPendingSafelyAsync();
    }

    // Attempt synchronization without interrupting the save operation.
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

    private Inspection CreateInspection()
    {
        return new Inspection
        {
            Title = Title,
            SiteName = SiteName,
            Status = Status,
            Priority = Priority,
            ScheduledOn = ScheduledOn,
            InspectorName = InspectorName,
            Notes = Notes,

            // New records must be synchronized with the API.
            RemoteId = null,
            PendingSync = true
        };
    }
}
