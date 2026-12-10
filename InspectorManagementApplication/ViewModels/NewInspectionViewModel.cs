
using InspectorManagementApplication.Commands;
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using InspectorManagementApplication.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace InspectorManagementApplication.ViewModels;

public class NewInspectionViewModel : BaseViewModel
{
    private static readonly string[] ValidStatuses =
        { "Pending", "In Progress", "Completed" };

    private static readonly string[] ValidPriorities =
        { "Low", "Medium", "High" };

    private readonly IInspectionRepository _repository;
    private readonly InspectionSyncService? _syncService;
    private readonly ILogger<NewInspectionViewModel> _logger;

    private Inspection? _editingInspection;
    private string _title = string.Empty;
    private string _siteName = string.Empty;
    private string _status = "Pending";
    private string _priority = "Medium";
    private DateTime _scheduledOn = DateTime.Today;
    private string _inspectorName = string.Empty;
    private bool _requiresFollowUp;
    private string? _photoPath;
    private readonly HashSet<string> _stagedPhotoPaths = new();
    private string _photoStatusMessage = string.Empty;
    private string _notes = string.Empty;
    private string _titleError = string.Empty;
    private string _siteNameError = string.Empty;
    private string _statusError = string.Empty;
    private string _priorityError = string.Empty;
    private string _scheduledOnError = string.Empty;
    private string _inspectorNameError = string.Empty;
    private string _saveResultMessage = string.Empty;
    private bool _isSaving;

    public string Title
    {
        get => _title;
        set { if (SetProperty(ref _title, value)) ValidateForm(); }
    }

    public string SiteName
    {
        get => _siteName;
        set { if (SetProperty(ref _siteName, value)) ValidateForm(); }
    }

    public string Status
    {
        get => _status;
        set { if (SetProperty(ref _status, value)) ValidateForm(); }
    }

    public string Priority
    {
        get => _priority;
        set { if (SetProperty(ref _priority, value)) ValidateForm(); }
    }

    public DateTime ScheduledOn
    {
        get => _scheduledOn;
        set { if (SetProperty(ref _scheduledOn, value)) ValidateForm(); }
    }

    public string InspectorName
    {
        get => _inspectorName;
        set { if (SetProperty(ref _inspectorName, value)) ValidateForm(); }
    }

    public bool RequiresFollowUp
    {
        get => _requiresFollowUp;
        set => SetProperty(ref _requiresFollowUp, value);
    }

    public string? PhotoPath
    {
        get => _photoPath;
        private set
        {
            if (SetProperty(ref _photoPath, value))
                OnPropertyChanged(nameof(HasPhoto));
        }
    }

    public bool HasPhoto =>
        !string.IsNullOrWhiteSpace(PhotoPath) && File.Exists(PhotoPath);

    public string PhotoStatusMessage
    {
        get => _photoStatusMessage;
        private set => SetProperty(ref _photoStatusMessage, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public string TitleError
    {
        get => _titleError;
        private set => SetProperty(ref _titleError, value);
    }

    public string SiteNameError
    {
        get => _siteNameError;
        private set => SetProperty(ref _siteNameError, value);
    }

    public string StatusError
    {
        get => _statusError;
        private set => SetProperty(ref _statusError, value);
    }

    public string PriorityError
    {
        get => _priorityError;
        private set => SetProperty(ref _priorityError, value);
    }

    public string ScheduledOnError
    {
        get => _scheduledOnError;
        private set => SetProperty(ref _scheduledOnError, value);
    }

    public string InspectorNameError
    {
        get => _inspectorNameError;
        private set => SetProperty(ref _inspectorNameError, value);
    }

    public string SaveResultMessage
    {
        get => _saveResultMessage;
        private set
        {
            if (SetProperty(ref _saveResultMessage, value))
                OnPropertyChanged(nameof(SaveResultColor));
        }
    }

    public Color SaveResultColor =>
        SaveResultMessage.StartsWith(
            "Unable to", StringComparison.Ordinal)
            ? Colors.Red
            : Colors.Green;

    public bool IsSaving
    {
        get => _isSaving;
        private set
        {
            if (SetProperty(ref _isSaving, value))
                SaveCommand.NotifyCanExecuteChanged();
        }
    }

    public bool IsEditing => _editingInspection != null;
    public string FormTitle => IsEditing ? "Edit Inspection" : "Create Inspection";
    public string SaveButtonText => IsEditing ? "Save Changes" : "Save Inspection";

    public bool IsFormValid =>
        string.IsNullOrWhiteSpace(TitleError) &&
        string.IsNullOrWhiteSpace(SiteNameError) &&
        string.IsNullOrWhiteSpace(StatusError) &&
        string.IsNullOrWhiteSpace(PriorityError) &&
        string.IsNullOrWhiteSpace(ScheduledOnError) &&
        string.IsNullOrWhiteSpace(InspectorNameError);

    public bool HasChanges => _editingInspection == null
        ? !string.IsNullOrWhiteSpace(Title) ||
          !string.IsNullOrWhiteSpace(SiteName) ||
          Status != "Pending" ||
          Priority != "Medium" ||
          ScheduledOn.Date != DateTime.Today ||
          !string.IsNullOrWhiteSpace(InspectorName) ||
          RequiresFollowUp ||
          !string.IsNullOrWhiteSpace(PhotoPath) ||
          !string.IsNullOrWhiteSpace(Notes)
        : Title != _editingInspection.Title ||
          SiteName != _editingInspection.SiteName ||
          Status != _editingInspection.Status ||
          Priority != _editingInspection.Priority ||
          ScheduledOn.Date != _editingInspection.ScheduledOn.Date ||
          InspectorName != _editingInspection.InspectorName ||
          RequiresFollowUp != _editingInspection.RequiresFollowUp ||
          PhotoPath != _editingInspection.PhotoPath ||
          Notes != _editingInspection.Notes;

    public event Action? InspectionSaved;
    public event Action? CancelRequested;

    public AsyncRelayCommand SaveCommand { get; }
    public AsyncRelayCommand CapturePhotoCommand { get; }
    public AsyncRelayCommand PickPhotoCommand { get; }
    public RelayCommand RemovePhotoCommand { get; }
    public RelayCommand CancelCommand { get; }

    public NewInspectionViewModel(
        IInspectionRepository repository,
        InspectionSyncService syncService,
        ILogger<NewInspectionViewModel>? logger = null)
    {
        _repository = repository;
        _syncService = syncService;
        _logger = logger ?? NullLogger<NewInspectionViewModel>.Instance;
        SaveCommand = new AsyncRelayCommand(
            SaveAsync,
            () => IsFormValid && !IsSaving);
        CapturePhotoCommand = new AsyncRelayCommand(CapturePhotoAsync);
        PickPhotoCommand = new AsyncRelayCommand(PickPhotoAsync);
        RemovePhotoCommand = new RelayCommand(RemovePhoto);
        CancelCommand = new RelayCommand(
            () => CancelRequested?.Invoke());
        ValidateForm();
    }

    public NewInspectionViewModel(IInspectionRepository repository)
    {
        _repository = repository;
        _logger = NullLogger<NewInspectionViewModel>.Instance;
        SaveCommand = new AsyncRelayCommand(
            SaveAsync,
            () => IsFormValid && !IsSaving);
        CapturePhotoCommand = new AsyncRelayCommand(CapturePhotoAsync);
        PickPhotoCommand = new AsyncRelayCommand(PickPhotoAsync);
        RemovePhotoCommand = new RelayCommand(RemovePhoto);
        CancelCommand = new RelayCommand(
            () => CancelRequested?.Invoke());
        ValidateForm();
    }

    public async Task LoadForEditAsync(int inspectionId)
    {
        Inspection? inspection = await _repository.GetByIdAsync(inspectionId);

        if (inspection == null)
            throw new InvalidOperationException(
                "The inspection could not be found.");

        _editingInspection = inspection;
        Title = inspection.Title;
        SiteName = inspection.SiteName;
        Status = inspection.Status;
        Priority = inspection.Priority;
        ScheduledOn = inspection.ScheduledOn;
        InspectorName = inspection.InspectorName;
        RequiresFollowUp = inspection.RequiresFollowUp;
        PhotoPath = inspection.PhotoPath;
        PhotoStatusMessage = string.Empty;
        Notes = inspection.Notes;
        SaveResultMessage = string.Empty;

        OnPropertyChanged(nameof(IsEditing));
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(SaveButtonText));
        OnPropertyChanged(nameof(HasChanges));
        ValidateForm();
    }

    private void ValidateForm()
    {
        TitleError = string.IsNullOrWhiteSpace(Title)
            ? "Inspection title is required."
            : Title.Trim().Length > 120
                ? "Title must be 120 characters or fewer."
                : string.Empty;

        SiteNameError = string.IsNullOrWhiteSpace(SiteName)
            ? "Site name is required."
            : SiteName.Trim().Length > 120
                ? "Site name must be 120 characters or fewer."
                : string.Empty;

        StatusError = ValidStatuses.Contains(Status)
            ? string.Empty
            : "Select a valid inspection status.";

        PriorityError = ValidPriorities.Contains(Priority)
            ? string.Empty
            : "Select a valid priority.";

        bool unchangedExistingPastDate =
            _editingInspection != null &&
            ScheduledOn.Date == _editingInspection.ScheduledOn.Date;

        ScheduledOnError = ScheduledOn.Date < DateTime.Today &&
                            !unchangedExistingPastDate
            ? "Scheduled date cannot be in the past."
            : string.Empty;

        InspectorNameError = string.IsNullOrWhiteSpace(InspectorName)
            ? "Inspector name is required."
            : InspectorName.Trim().Length > 100
                ? "Inspector name must be 100 characters or fewer."
                : string.Empty;

        OnPropertyChanged(nameof(IsFormValid));
        OnPropertyChanged(nameof(HasChanges));
        SaveCommand.NotifyCanExecuteChanged();
    }

    private async Task SaveAsync()
    {
        ValidateForm();
        if (!IsFormValid)
            return;

        IsSaving = true;
        SaveResultMessage = string.Empty;

        try
        {
            string? previousPhotoPath = _editingInspection?.PhotoPath;
            Inspection inspection = _editingInspection ?? new Inspection();
            inspection.Title = Title.Trim();
            inspection.SiteName = SiteName.Trim();
            inspection.Status = Status;
            inspection.Priority = Priority;
            inspection.ScheduledOn = ScheduledOn.Date;
            inspection.InspectorName = InspectorName.Trim();
            inspection.RequiresFollowUp = RequiresFollowUp;
            inspection.PhotoPath = PhotoPath;
            inspection.Notes = Notes.Trim();
            inspection.PendingSync = true;

            if (_editingInspection == null)
            {
                inspection.RemoteId = null;
                await _repository.AddAsync(inspection);
                _editingInspection = inspection;
            }
            else
            {
                await _repository.UpdateAsync(inspection);
            }

            SaveResultMessage =
                "Saved on this device. Synchronization is queued.";

            await DeleteReplacedPhotoIfUnusedAsync(
                previousPhotoPath,
                inspection.Id,
                PhotoPath);
            await CleanupStagedPhotosAsync(PhotoPath);
            OnPropertyChanged(nameof(HasChanges));
            InspectionSaved?.Invoke();

            // Do not keep the form open while waiting for a network request.
            _ = SyncPendingSafelyAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Inspection save failed.");
            SaveResultMessage =
                "Unable to save the inspection. Your changes are still on this form; please try again.";
        }
        finally
        {
            IsSaving = false;
        }
    }

    public async Task DiscardStagedPhotosAsync()
    {
        await CleanupStagedPhotosAsync(null);

        if (_editingInspection != null)
            PhotoPath = _editingInspection.PhotoPath;
        else
            PhotoPath = null;
    }

    private async Task CapturePhotoAsync() =>
        await SelectPhotoAsync(capture: true);

    private async Task PickPhotoAsync() =>
        await SelectPhotoAsync(capture: false);

    private async Task SelectPhotoAsync(bool capture)
    {
        PhotoStatusMessage = string.Empty;

        if (capture && !MediaPicker.Default.IsCaptureSupported)
        {
            PhotoStatusMessage =
                "Photo capture is not supported on this device. You can choose a photo from the gallery.";
            return;
        }

        try
        {
            FileResult? photo = capture
                ? await MediaPicker.Default.CapturePhotoAsync()
                : await MediaPicker.Default.PickPhotoAsync();

            if (photo == null)
                return;

            string extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
            if (extension is not ".jpg" and not ".jpeg" and not ".png" and not ".webp" and not ".heic")
                extension = ".jpg";

            string destinationPath = Path.Combine(
                FileSystem.AppDataDirectory,
                $"inspection-photo-{Guid.NewGuid():N}{extension}");

            await using Stream source = await photo.OpenReadAsync();
            await using FileStream destination = new(
                destinationPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None);
            await source.CopyToAsync(destination);

            PhotoPath = destinationPath;
            _stagedPhotoPaths.Add(destinationPath);
            PhotoStatusMessage = "Photo added to this inspection.";
            OnPropertyChanged(nameof(HasChanges));
        }
        catch (PermissionException)
        {
            // If camera or photo-library permission is denied, keep the form usable without a photo and explain how to continue.
            PhotoStatusMessage =
                "Permission was denied. No photo was added; you can continue without one or enable access in device settings.";
        }
        catch (OperationCanceledException)
        {
            // Closing the native picker is not an error and leaves the current photo unchanged.
        }
        catch (FeatureNotSupportedException)
        {
            PhotoStatusMessage =
                "This photo option is not supported on this device.";
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unable to select an inspection photo.");
            PhotoStatusMessage =
                "The photo could not be added. Please try again or continue without one.";
        }
    }

    private void RemovePhoto()
    {
        PhotoPath = null;
        PhotoStatusMessage = "Photo will be removed when you save.";
        OnPropertyChanged(nameof(HasChanges));
    }

    private async Task DeleteReplacedPhotoIfUnusedAsync(
        string? previousPath,
        int inspectionId,
        string? currentPath)
    {
        if (string.IsNullOrWhiteSpace(previousPath) ||
            string.Equals(previousPath, currentPath, StringComparison.Ordinal))
        {
            return;
        }

        string appDataDirectory = Path.GetFullPath(
            FileSystem.AppDataDirectory) + Path.DirectorySeparatorChar;
        string fullPath = Path.GetFullPath(previousPath);

        if (!fullPath.StartsWith(
            appDataDirectory,
            StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            List<Inspection> inspections = await _repository.GetAllAsync();
            bool usedByAnotherInspection = inspections.Any(inspection =>
                inspection.Id != inspectionId &&
                string.Equals(
                    inspection.PhotoPath,
                    previousPath,
                    StringComparison.OrdinalIgnoreCase));

            if (!usedByAnotherInspection)
                File.Delete(fullPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unable to remove the replaced inspection photo.");
        }
    }

    private async Task CleanupStagedPhotosAsync(string? keepPath)
    {
        foreach (string stagedPath in _stagedPhotoPaths.ToArray())
        {
            if (string.Equals(stagedPath, keepPath, StringComparison.Ordinal))
                continue;

            try
            {
                await Task.Run(() => File.Delete(stagedPath));
                _stagedPhotoPaths.Remove(stagedPath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unable to clean up a temporary inspection photo.");
            }
        }

        if (keepPath != null)
            _stagedPhotoPaths.Remove(keepPath);
    }

    private async Task SyncPendingSafelyAsync()
    {
        if (_syncService == null)
            return;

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
