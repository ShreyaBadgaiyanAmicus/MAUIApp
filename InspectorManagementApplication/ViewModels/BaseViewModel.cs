using System.ComponentModel;
using System.Runtime.CompilerServices;
using InspectorManagementApplication.Services;

namespace InspectorManagementApplication.ViewModels;

public class BaseViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly IConnectivityService? _connectivityService;

    private bool _isOffline;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsOffline
    {
        get => _isOffline;
        private set => SetProperty(ref _isOffline, value);
    }

    public string ConnectivityMessage =>
        IsOffline
            ? "You are currently offline. Some features may be unavailable."
            : string.Empty;

    protected BaseViewModel(
        IConnectivityService? connectivityService = null)
    {
        _connectivityService = connectivityService;

        if (_connectivityService != null)
        {
            IsOffline = !_connectivityService.IsConnected;

            _connectivityService.ConnectivityChanged +=
                OnConnectivityChanged;
        }
    }

    private void OnConnectivityChanged(bool isConnected)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            IsOffline = !isConnected;
            OnPropertyChanged(nameof(ConnectivityMessage));
        });
    }

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(
        ref T backingField,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(backingField, value))
            return false;

        backingField = value;
        OnPropertyChanged(propertyName);

        return true;
    }

    public void Dispose()
    {
        if (_connectivityService != null)
        {
            _connectivityService.ConnectivityChanged -=
                OnConnectivityChanged;
        }
    }
}
