
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;

namespace InspectorManagementApplication.Services;

public class InspectionSyncService : IDisposable
{
    private readonly IInspectionRepository _repository;
    private readonly IApiService _apiService;
    private readonly IConnectivityService _connectivityService;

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
        IConnectivityService connectivityService)
    {
        _repository = repository;
        _apiService = apiService;
        _connectivityService = connectivityService;

        _connectivityService.ConnectivityChanged +=
            OnConnectivityChanged;
    }

    public async Task SyncPendingAsync()
    {
        if (!_connectivityService.IsConnected)
        {
            UpdateStatus("Offline. Changes saved locally.");
            return;
        }

        await _syncLock.WaitAsync();

        try
        {
            // Check connectivity again after acquiring the lock.
            if (!_connectivityService.IsConnected)
            {
                UpdateStatus("Offline. Changes saved locally.");
                return;
            }

            List<Inspection> pendingInspections =
                await _repository.GetPendingSyncAsync();

            if (pendingInspections.Count == 0)
            {
                UpdateStatus("All changes synchronized.");
                return;
            }

            IsSyncing = true;
            SyncStateChanged?.Invoke();

            UpdateStatus(
                $"Synchronizing {pendingInspections.Count} inspection(s)...");

            int syncedCount = 0;
            int failedCount = 0;

            foreach (Inspection inspection in pendingInspections)
            {
                if (!_connectivityService.IsConnected)
                {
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

                        // Save the generated server ID.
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
                }
                catch (Exception)
                {
                    failedCount++;

                    // Preserve the pending state for another attempt.
                    inspection.PendingSync = true;

                    // Do not expose raw exception details to the UI.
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
            UpdateStatus("Offline. Changes saved locally.");
            return;
        }

        try
        {
            await SyncPendingAsync();
        }
        catch (Exception)
        {
            // Never display internal exception details to the user.
            UpdateStatus(
                "Synchronization could not be completed. Pending changes are saved locally.");
        }
    }

    public void Dispose()
    {
        _connectivityService.ConnectivityChanged -=
            OnConnectivityChanged;
    }
}
