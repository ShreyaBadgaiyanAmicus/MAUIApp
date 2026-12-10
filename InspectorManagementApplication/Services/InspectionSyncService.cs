
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication.Services;

public class InspectionSyncService : IDisposable
{
    private readonly IInspectionRepository _repository;
    private readonly IApiService _apiService;
    private readonly IConnectivityService _connectivityService;
    private readonly ILogger<InspectionSyncService> _logger;

    // Prevent overlapping synchronization operations.
    private readonly SemaphoreSlim _syncLock = new(1, 1);

    public bool IsSyncing { get; private set; }

    public string SyncStatusMessage { get; private set; } =
        "Not synchronized yet.";

    public event Action<string>? SyncStatusChanged;

    public event Action? SyncStateChanged;

    public InspectionSyncService(
        IInspectionRepository repository,
        IApiService apiService,
        IConnectivityService connectivityService,
        ILogger<InspectionSyncService> logger)
    {
        _repository = repository;
        _apiService = apiService;
        _connectivityService = connectivityService;
        _logger = logger;

        _connectivityService.ConnectivityChanged +=
            OnConnectivityChanged;

        _logger.LogInformation(
            "Inspection synchronization service initialized.");
    }

    public async Task SyncPendingAsync()
    {
        if (!_connectivityService.IsConnected)
        {
            _logger.LogWarning(
                "Synchronization skipped because the device is offline.");

            UpdateStatus("Offline. Changes saved locally.");
            return;
        }

        await _syncLock.WaitAsync();

        try
        {
            // Check connectivity again after acquiring the lock.
            if (!_connectivityService.IsConnected)
            {
                _logger.LogWarning(
                    "Synchronization cancelled because connectivity was lost.");

                UpdateStatus("Offline. Changes saved locally.");
                return;
            }

            List<Inspection> pendingInspections =
                await _repository.GetPendingSyncAsync();

            if (pendingInspections.Count == 0)
            {
                _logger.LogInformation(
                    "No pending inspections require synchronization.");

                UpdateStatus("All changes synchronized.");
                return;
            }

            IsSyncing = true;
            SyncStateChanged?.Invoke();

            _logger.LogInformation(
                "Starting synchronization of {PendingCount} inspection(s).",
                pendingInspections.Count);

            UpdateStatus(
                $"Synchronizing {pendingInspections.Count} inspection(s)...");

            int syncedCount = 0;
            int failedCount = 0;

            foreach (Inspection inspection in pendingInspections)
            {
                if (!_connectivityService.IsConnected)
                {
                    _logger.LogWarning(
                        "Connectivity lost during synchronization.");

                    break;
                }

                try
                {
                    if (string.IsNullOrWhiteSpace(inspection.RemoteId))
                    {
                        // New local inspection: create it on the API.
                        Inspection createdInspection =
                            await _apiService.CreateInspectionAsync(
                                inspection);

                        if (string.IsNullOrWhiteSpace(
                            createdInspection.RemoteId))
                        {
                            throw new InvalidOperationException(
                                "The API did not return an inspection ID.");
                        }

                        inspection.RemoteId =
                            createdInspection.RemoteId;
                    }
                    else
                    {
                        // Existing server inspection: update it.
                        Inspection updatedInspection =
                            await _apiService.UpdateInspectionAsync(
                                inspection.RemoteId,
                                inspection);

                        inspection.RemoteId =
                            updatedInspection.RemoteId
                            ?? inspection.RemoteId;
                    }

                    // Only mark as synchronized after API success.
                    inspection.PendingSync = false;

                    // Persist both RemoteId and PendingSync locally.
                    await _repository.UpdateAsync(inspection);

                    syncedCount++;

                    _logger.LogDebug(
                        "Inspection {InspectionId} synchronized successfully.",
                        inspection.Id);
                }
                catch (Exception ex)
                {
                    failedCount++;

                    // Preserve the pending state for another attempt.
                    inspection.PendingSync = true;

                    _logger.LogError(
                        ex,
                        "Failed to synchronize inspection {InspectionId}.",
                        inspection.Id);

                    UpdateStatus(
                        $"Could not synchronize '{inspection.Title}'. It will be retried.");
                }
            }

            if (!_connectivityService.IsConnected)
            {
                UpdateStatus(
                    $"{syncedCount} synchronized. Remaining changes are saved locally.");
            }
            else if (failedCount > 0)
            {
                UpdateStatus(
                    $"{syncedCount} synchronized, {failedCount} failed. Pending changes will be retried.");
            }
            else
            {
                UpdateStatus(
                    $"Successfully synchronized {syncedCount} inspection(s).");
            }

            _logger.LogInformation(
                "Synchronization completed. Successful: {SyncedCount}, Failed: {FailedCount}.",
                syncedCount,
                failedCount);
        }
        finally
        {
            IsSyncing = false;
            SyncStateChanged?.Invoke();

            _syncLock.Release();
        }
    }

    private void UpdateStatus(string message)
    {
        SyncStatusMessage = message;

        SyncStatusChanged?.Invoke(message);
        SyncStateChanged?.Invoke();
    }

    private async void OnConnectivityChanged(bool isConnected)
    {
        if (!isConnected)
        {
            _logger.LogWarning(
                "Device disconnected from the network.");

            UpdateStatus("Offline. Changes saved locally.");
            return;
        }

        _logger.LogInformation(
            "Network connectivity restored. Starting synchronization.");

        try
        {
            await SyncPendingAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Synchronization failed after network connectivity was restored.");

            UpdateStatus(
                "Synchronization could not be completed. Pending changes are saved locally.");
        }
    }

    public void Dispose()
    {
        _connectivityService.ConnectivityChanged -=
            OnConnectivityChanged;

        _syncLock.Dispose();

        _logger.LogInformation(
            "Inspection synchronization service disposed.");
    }
}
