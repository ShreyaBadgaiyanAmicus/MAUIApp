
using System.Collections.ObjectModel;
using System.Windows.Input;
using InspectorManagementApplication.Commands;
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using InspectorManagementApplication.Services;

namespace InspectorManagementApplication.ViewModels;

public class InspectionListViewModel : BaseViewModel
{
    private const string LastStatusFilterKey = "LastStatusFilter";

    private readonly IInspectionRepository _repository;
    private readonly InspectionFileService _fileService;
    private readonly IApiService? _apiService;
    private readonly InspectionSyncService? _syncService;

    // Prevent overlapping API refresh operations.
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    private bool _isBusy;
    private bool _isCollectionViewVisible = true;
    private bool _isListViewVisible;
    private bool _hasInspections;
    private bool _isSyncing;
    private Inspection? _selectedInspection;
    private string _searchText = string.Empty;
    private string _statusFilter = "All";
    private string _fileOperationMessage = string.Empty;
    private string _syncStatusMessage = "Not synchronized yet.";
    private string _refreshStatusMessage = string.Empty;
    private int _pendingSyncCount;

    private List<Inspection> _allInspections = new();

    public ObservableCollection<Inspection> Inspections { get; } = new();

    public List<string> StatusFilters { get; } = new()
    {
        "All",
        "Pending",
        "In Progress",
        "Completed"
    };

    public AsyncRelayCommand LoadInspectionsCommand { get; private set; } = null!;
    public AsyncRelayCommand ExportCommand { get; private set; } = null!;
    public AsyncRelayCommand ImportCommand { get; private set; } = null!;

    public ICommand ShowCollectionViewCommand { get; private set; } = null!;
    public ICommand ShowListViewCommand { get; private set; } = null!;
    public ICommand SelectInspectionCommand { get; private set; } = null!;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                LoadInspectionsCommand.NotifyCanExecuteChanged();
                ExportCommand.NotifyCanExecuteChanged();
                ImportCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool IsCollectionViewVisible
    {
        get => _isCollectionViewVisible;
        set => SetProperty(ref _isCollectionViewVisible, value);
    }

    public bool IsListViewVisible
    {
        get => _isListViewVisible;
        set => SetProperty(ref _isListViewVisible, value);
    }

    public bool HasInspections
    {
        get => _hasInspections;
        set => SetProperty(ref _hasInspections, value);
    }

    public bool IsSyncing
    {
        get => _isSyncing;
        set => SetProperty(ref _isSyncing, value);
    }

    public int PendingSyncCount
    {
        get => _pendingSyncCount;
        set => SetProperty(ref _pendingSyncCount, value);
    }

    public Inspection? SelectedInspection
    {
        get => _selectedInspection;
        set => SetProperty(ref _selectedInspection, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public string StatusFilter
    {
        get => _statusFilter;
        set
        {
            if (SetProperty(ref _statusFilter, value))
            {
                Preferences.Default.Set(
                    LastStatusFilterKey,
                    _statusFilter);

                ApplyFilter();
            }
        }
    }

    public string FileOperationMessage
    {
        get => _fileOperationMessage;
        set => SetProperty(ref _fileOperationMessage, value);
    }

    public string SyncStatusMessage
    {
        get => _syncStatusMessage;
        set => SetProperty(ref _syncStatusMessage, value);
    }

    public string RefreshStatusMessage
    {
        get => _refreshStatusMessage;
        set => SetProperty(ref _refreshStatusMessage, value);
    }

    // Main constructor used by dependency injection.
    public InspectionListViewModel(
        IInspectionRepository repository,
        InspectionFileService fileService,
        IApiService apiService,
        InspectionSyncService syncService,
        IConnectivityService connectivityService)
        : base(connectivityService)
    {
        _repository = repository;
        _fileService = fileService;
        _apiService = apiService;
        _syncService = syncService;

        InitializeCommands();
        SubscribeToSyncEvents();

        SyncStatusMessage = _syncService.SyncStatusMessage;
        IsSyncing = _syncService.IsSyncing;
    }

    // Compatibility constructor for existing callers and tests.
    public InspectionListViewModel(
        IInspectionRepository repository,
        InspectionFileService fileService,
        IApiService? apiService,
        IConnectivityService? connectivityService)
        : base(connectivityService)
    {
        _repository = repository;
        _fileService = fileService;
        _apiService = apiService;

        InitializeCommands();
    }

    public InspectionListViewModel(
        IInspectionRepository repository,
        InspectionFileService fileService,
        IApiService? apiService)
        : this(repository, fileService, apiService, null)
    {
    }

    public InspectionListViewModel(
        IInspectionRepository repository,
        InspectionFileService fileService)
        : this(repository, fileService, null, null)
    {
    }

    public InspectionListViewModel(IInspectionRepository repository)
        : this(repository, new InspectionFileService(repository), null, null)
    {
    }

    private void InitializeCommands()
    {
        string savedFilter = Preferences.Default.Get(
            LastStatusFilterKey,
            "All");

        _statusFilter = StatusFilters.Contains(savedFilter)
            ? savedFilter
            : "All";

        LoadInspectionsCommand = new AsyncRelayCommand(
            LoadInspectionsAsync,
            () => !IsBusy);

        ExportCommand = new AsyncRelayCommand(
            ExportInspectionsAsync,
            () => !IsBusy);

        ImportCommand = new AsyncRelayCommand(
            ImportInspectionsAsync,
            () => !IsBusy);

        ShowCollectionViewCommand = new Command(ShowCollectionView);
        ShowListViewCommand = new Command(ShowListView);
        SelectInspectionCommand = new Command<Inspection>(SelectInspection);
    }

    private void SubscribeToSyncEvents()
    {
        if (_syncService == null)
            return;

        _syncService.SyncStatusChanged += OnSyncStatusChanged;
        _syncService.SyncStateChanged += OnSyncStateChanged;
    }

    public void UnsubscribeFromSyncEvents()
    {
        if (_syncService == null)
            return;

        _syncService.SyncStatusChanged -= OnSyncStatusChanged;
        _syncService.SyncStateChanged -= OnSyncStateChanged;
    }

    public void SubscribeToSyncEventsAgain()
    {
        if (_syncService == null)
            return;

        UnsubscribeFromSyncEvents();
        SubscribeToSyncEvents();
    }

    private void OnSyncStatusChanged(string message)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            SyncStatusMessage = message;
        });
    }

    private void OnSyncStateChanged()
    {
        if (_syncService == null)
            return;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            bool wasSyncing = IsSyncing;

            IsSyncing = _syncService.IsSyncing;
            SyncStatusMessage = _syncService.SyncStatusMessage;

            if (wasSyncing && !IsSyncing)
            {
                _ = ReloadAfterSyncAsync();
            }
        });
    }

    private async Task ReloadAfterSyncAsync()
    {
        try
        {
            await LoadFromLocalDatabaseAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Unable to reload inspections after sync: {ex.Message}");
        }
    }

    private void ShowCollectionView()
    {
        IsCollectionViewVisible = true;
        IsListViewVisible = false;
    }

    private void ShowListView()
    {
        IsCollectionViewVisible = false;
        IsListViewVisible = true;
    }

    private void SelectInspection(Inspection? inspection)
    {
        SelectedInspection = inspection;
    }

    private void ApplyFilter()
    {
        List<Inspection> filteredInspections = _allInspections
            .Where(inspection =>
            {
                bool matchesSearch =
                    string.IsNullOrWhiteSpace(SearchText) ||
                    inspection.Title.Contains(
                        SearchText, StringComparison.OrdinalIgnoreCase) ||
                    inspection.SiteName.Contains(
                        SearchText, StringComparison.OrdinalIgnoreCase) ||
                    inspection.Status.Contains(
                        SearchText, StringComparison.OrdinalIgnoreCase) ||
                    inspection.Priority.Contains(
                        SearchText, StringComparison.OrdinalIgnoreCase) ||
                    inspection.InspectorName.Contains(
                        SearchText, StringComparison.OrdinalIgnoreCase);

                bool matchesStatus =
                    StatusFilter == "All" ||
                    string.Equals(
                        inspection.Status,
                        StatusFilter,
                        StringComparison.OrdinalIgnoreCase);

                return matchesSearch && matchesStatus;
            })
            .ToList();

        Inspections.Clear();
        HasInspections = filteredInspections.Count > 0;

        foreach (Inspection inspection in filteredInspections)
        {
            Inspections.Add(inspection);
        }
    }

    // Load local data first, then refresh from the API in the background.
    public async Task LoadInspectionsAsync()
    {
        try
        {
            IsBusy = true;
            FileOperationMessage = string.Empty;

            await LoadFromLocalDatabaseAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Local inspection loading failed: {ex.Message}");

            RefreshStatusMessage =
                "Unable to load locally saved inspections.";
        }
        finally
        {
            IsBusy = false;
        }

        _ = RefreshFromApiInBackgroundAsync();
    }

    private async Task LoadFromLocalDatabaseAsync()
    {
        _allInspections = await _repository.GetAllAsync();

        PendingSyncCount = _allInspections.Count(
            inspection => inspection.PendingSync);

        ApplyFilter();
    }

    // Refresh server records without overwriting pending local changes.
    private async Task<int> RefreshFromApiAsync()
    {
        if (_apiService == null)
        {
            throw new InvalidOperationException(
                "API service is not available.");
        }

        if (IsOffline)
        {
            RefreshStatusMessage =
                "Offline. Showing locally saved data.";

            return 0;
        }

        if (_syncService?.IsSyncing == true)
        {
            RefreshStatusMessage =
                "Synchronization is in progress. Server refresh skipped.";

            return 0;
        }

        List<Inspection> apiInspections =
            await _apiService.GetInspectionsAsync();

        // Connectivity may have changed while the GET request was running.
        if (IsOffline)
        {
            RefreshStatusMessage =
                "Connection lost. Showing locally saved data.";

            return 0;
        }

        if (_syncService?.IsSyncing == true)
        {
            RefreshStatusMessage =
                "Synchronization started. Server refresh skipped.";

            return 0;
        }

        foreach (Inspection apiInspection in apiInspections)
        {
            // Stop processing server records if the network disconnects.
            if (IsOffline)
            {
                RefreshStatusMessage =
                    "Connection lost. Showing locally saved data.";

                break;
            }

            if (_syncService?.IsSyncing == true)
            {
                RefreshStatusMessage =
                    "Synchronization started. Remaining server records skipped.";

                break;
            }

            if (string.IsNullOrWhiteSpace(apiInspection.RemoteId))
                continue;

            List<Inspection> localInspections =
                await _repository.GetAllAsync();

            Inspection? existingInspection = localInspections
                .FirstOrDefault(
                    item => item.RemoteId == apiInspection.RemoteId);

            if (existingInspection != null)
            {
                Inspection? localInspection =
                    await _repository.GetByIdAsync(existingInspection.Id);

                if (localInspection == null || localInspection.PendingSync)
                    continue;

                localInspection.Title = apiInspection.Title;
                localInspection.SiteName = apiInspection.SiteName;
                localInspection.Status = apiInspection.Status;
                localInspection.Priority = apiInspection.Priority;
                localInspection.ScheduledOn = apiInspection.ScheduledOn;
                localInspection.InspectorName = apiInspection.InspectorName;
                localInspection.Notes = apiInspection.Notes;

                await _repository.UpdateAsync(localInspection);
            }
            else
            {
                apiInspection.PendingSync = false;
                await _repository.AddAsync(apiInspection);
            }
        }

        await LoadFromLocalDatabaseAsync();

        return apiInspections.Count;
    }

    // Refresh server data without blocking the local-first screen.
    private async Task RefreshFromApiInBackgroundAsync()
    {
        if (_apiService == null)
            return;

        if (IsOffline)
        {
            RefreshStatusMessage =
                "Offline. Showing locally saved data.";

            return;
        }

        // Do not queue duplicate refresh operations.
        if (!await _refreshLock.WaitAsync(0))
            return;

        try
        {
            if (IsOffline)
            {
                RefreshStatusMessage =
                    "Offline. Showing locally saved data.";

                return;
            }

            if (_syncService?.IsSyncing == true)
            {
                RefreshStatusMessage =
                    "Synchronization is in progress. Showing local data.";

                return;
            }

            RefreshStatusMessage = "Refreshing data from server...";

            int count = await RefreshFromApiAsync();

            if (!IsOffline)
            {
                RefreshStatusMessage =
                    $"Data refreshed. {count} server inspection(s) checked.";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Background API refresh failed: {ex.Message}");

            RefreshStatusMessage =
                "Showing locally saved data. Server refresh is unavailable.";
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private async Task ExportInspectionsAsync()
    {
        try
        {
            IsBusy = true;
            FileOperationMessage = string.Empty;

            await _fileService.ExportAsync();

            FileOperationMessage =
                $"Export successful. File saved to: {_fileService.ExportFilePath}";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Export failed: {ex.Message}");

            FileOperationMessage =
                "Unable to export inspections. Please try again.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ImportInspectionsAsync()
    {
        try
        {
            IsBusy = true;
            FileOperationMessage = string.Empty;

            int importedCount = await _fileService.ImportAsync();

            await LoadFromLocalDatabaseAsync();

            FileOperationMessage =
                $"Import successful. {importedCount} inspection(s) processed.";

            if (_syncService != null)
                _ = _syncService.SyncPendingAsync();
        }
        catch (FileNotFoundException)
        {
            FileOperationMessage =
                "Export file not found. Export inspections before importing.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Import failed: {ex.Message}");

            FileOperationMessage =
                "Unable to import inspections. Please check the JSON file.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
