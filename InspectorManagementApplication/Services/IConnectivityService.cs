
namespace InspectorManagementApplication.Services;

public interface IConnectivityService
{
    bool IsConnected { get; }

    event Action<bool>? ConnectivityChanged;
}
