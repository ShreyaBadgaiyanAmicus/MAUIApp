
using System.Collections.ObjectModel;
using System.Windows.Input;
using InspectorManagementApplication.Commands;
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using InspectorManagementApplication.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace InspectorManagementApplication.ViewModels;

public class InspectionListViewModel : BaseViewModel
{
    private const string LastStatusFilterKey = "LastStatusFilter";

    private readonly IInspectionRepository _repository;
    private readonly InspectionFileService _fileService;
    private readonly IApiService? _apiService;
    private readonly InspectionSyncService? _syncService;
    private readonly ILogger<InspectionListViewModel> _logger;

    // Prevent automatic and manual refreshes from overlapping.
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    private bool _isBusy;
    private bool _isPullToRefreshing;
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
    private ObservableCollection<Inspection> _inspections = new();

    private List<Inspection> _allInspections = new();

    public ObservableCollection<Inspection> Inspections
    {
        get => _inspections;
        private set => SetProperty(ref _inspections, value);
    }

    public List<string> StatusFilters { get; } = new()
    {
        "All",
        "Pending",
        "In Progress",
        "Completed"
    };

    public AsyncRelayCommand LoadInspectionsCommand { get; private set; } = null!;
    public AsyncRelayCommand PullToRefreshCommand { get; private set; } = null!;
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

    // Controls only the manual pull-to-refresh indicator.
    public bool IsPullToRefreshing
    {
        get => _isPullToRefreshing;
        set => SetProperty(ref _isPullToRefreshing, value);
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

    public InspectionListViewModel(
        IInspectionRepository repository,
        InspectionFileService fileService,
        IApiService apiService,
        InspectionSyncService syncService,
        IConnectivityService connectivityService,
        ILogger<InspectionListViewModel>? logger = null)
        : base(connectivityService)
    {
        _repository = repository;
        _fileService = fileService;
        _apiService = apiService;
        _syncService = syncService;
        _logger = logger ?? NullLogger<InspectionListViewModel>.Instance;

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
        _logger = NullLogger<InspectionListViewModel>.Instance;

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

        PullToRefreshCommand = new AsyncRelayCommand(
            PullToRefreshAsync);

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
                _ = ReloadAfterSyncAsync();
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
            _logger.LogError(
                ex,
                "Unable to reload inspections after synchronization.");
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

        HasInspections = filteredInspections.Count > 0;

        // Replace the collection in one notification instead of raising one per item.
        Inspections = new ObservableCollection<Inspection>(filteredInspections);
    }

    // Page opening: load local data immediately, then synchronize and refresh silently.
    public async Task LoadInspectionsAsync()
    {
        try
        {
            FileOperationMessage = string.Empty;

            await LoadFromLocalDatabaseAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Local inspection loading failed.");

            RefreshStatusMessage =
                "Unable to load locally saved inspections.";
        }

        // Run network operations in the background without showing a loader.
        _ = RefreshFromApiInBackgroundAsync();
    }

    private async Task LoadFromLocalDatabaseAsync()
    {
        _allInspections = await _repository.GetAllAsync();

        PendingSyncCount = _allInspections.Count(
            inspection => inspection.PendingSync);

        ApplyFilter();
    }

    // Manual pull-to-refresh.
    private async Task PullToRefreshAsync()
    {
        await _refreshLock.WaitAsync();

        try
        {
            IsPullToRefreshing = true;

            if (_apiService == null)
            {
                RefreshStatusMessage = "API service is unavailable.";
                return;
            }

            if (IsOffline)
            {
                RefreshStatusMessage =
                    "Offline. Showing locally saved data.";
                return;
            }

            int count = await RefreshFromApiAsync();

            if (!IsOffline)
            {
                RefreshStatusMessage =
                    $"Data refreshed. {count} server inspection(s) checked.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Manual API refresh failed.");

            RefreshStatusMessage =
                "Showing locally saved data. Server refresh is unavailable.";
        }
        finally
        {
            IsPullToRefreshing = false;
            _refreshLock.Release();
        }
    }

    // Fetch server records and merge them without overwriting pending local changes.
    private async Task<int> RefreshFromApiAsync()
    {
        if (_apiService == null)
            throw new InvalidOperationException("API service is not available.");

        if (IsOffline)
        {
            RefreshStatusMessage =
                "Offline. Showing locally saved data.";

            return 0;
        }

        if (_syncService?.IsSyncing == true)
        {
            RefreshStatusMessage =
                "Synchronization is in progress. Showing local data.";

            return 0;
        }

        List<Inspection> apiInspections =
            await _apiService.GetInspectionsAsync();

        if (IsOffline || _syncService?.IsSyncing == true)
        {
            RefreshStatusMessage =
                "Connection or synchronization state changed. Showing local data.";

            return 0;
        }

        List<Inspection> localInspections =
            await _repository.GetAllAsync();

        Dictionary<string, Inspection> localByRemoteId = localInspections
            .Where(item => !string.IsNullOrWhiteSpace(item.RemoteId))
            .GroupBy(item => item.RemoteId)
            .ToDictionary(
                group => group.Key,
                group => group.First());

        foreach (Inspection apiInspection in apiInspections)
        {
            if (IsOffline || _syncService?.IsSyncing == true)
                break;

            if (string.IsNullOrWhiteSpace(apiInspection.RemoteId))
                continue;

            if (localByRemoteId.TryGetValue(
                apiInspection.RemoteId,
                out Inspection? localInspection))
            {
                // Never overwrite locally modified, unsynchronized records.
                if (localInspection.PendingSync)
                    continue;

                localInspection.Title = apiInspection.Title;
                localInspection.SiteName = apiInspection.SiteName;
                localInspection.Status = apiInspection.Status;
                localInspection.Priority = apiInspection.Priority;
                localInspection.ScheduledOn = apiInspection.ScheduledOn;
                localInspection.InspectorName = apiInspection.InspectorName;
                localInspection.RequiresFollowUp =
                    apiInspection.RequiresFollowUp;
                localInspection.Notes = apiInspection.Notes;

                await _repository.UpdateAsync(localInspection);
            }
            else
            {
                apiInspection.PendingSync = false;

                await _repository.AddAsync(apiInspection);

                localByRemoteId[apiInspection.RemoteId] = apiInspection;
            }
        }

        await LoadFromLocalDatabaseAsync();

        return apiInspections.Count;
    }

    // Automatic refresh: synchronize pending changes first, then fetch server records.
    private async Task RefreshFromApiInBackgroundAsync()
    {
        if (_apiService == null)
            return;

        await _refreshLock.WaitAsync();

        try
        {
            if (IsOffline)
            {
                RefreshStatusMessage =
                    "Offline. Showing locally saved data.";
                return;
            }

            // First upload any local changes waiting to be synchronized.
            if (_syncService != null)
            {
                try
                {
                    await _syncService.SyncPendingAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Automatic synchronization failed.");
                }
            }

            // The connection may have dropped during synchronization.
            if (IsOffline)
            {
                RefreshStatusMessage =
                    "Offline. Showing locally saved data.";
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
            _logger.LogError(
                ex,
                "Background API refresh failed.");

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
            _logger.LogError(
                ex,
                "Inspection export failed.");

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
            _logger.LogError(
                ex,
                "Inspection import failed.");

            FileOperationMessage =
                "Unable to import inspections. Please check the JSON file.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
