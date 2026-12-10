
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace InspectorManagementApplication.Commands;

public class AsyncRelayCommand : ICommand
{
    private readonly Func<Task> _execute;
    private readonly Func<bool>? _canExecute;
    private readonly ILogger<AsyncRelayCommand> _logger;

    private bool _isExecuting;

    public event EventHandler? CanExecuteChanged;

    public AsyncRelayCommand(
        Func<Task> execute,
        Func<bool>? canExecute = null,
        ILogger<AsyncRelayCommand>? logger = null)
    {
        _execute = execute;
        _canExecute = canExecute;
        _logger = logger ?? NullLogger<AsyncRelayCommand>.Instance;
    }

    public bool CanExecute(object? parameter)
    {
        return !_isExecuting &&
               (_canExecute == null || _canExecute());
    }

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
            return;

        _isExecuting = true;
        NotifyCanExecuteChanged();

        try
        {
            await _execute();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Async command execution failed.");
        }
        finally
        {
            _isExecuting = false;
            NotifyCanExecuteChanged();
        }
    }

    public void NotifyCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
