
using System.Text.RegularExpressions;
using InspectorManagementApplication.Commands;
using InspectorManagementApplication.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace InspectorManagementApplication.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private const string ValidEmail = "admin@example.com";
    private const string ValidPassword = "Admin@123";
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);

    private readonly AuthSessionService _authSessionService;
    private readonly ILogger<LoginViewModel> _logger;

    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _emailError = string.Empty;
    private string _passwordError = string.Empty;
    private string _loginMessage = string.Empty;

    public AsyncRelayCommand LoginCommand { get; }

    public LoginViewModel(
        AuthSessionService authSessionService,
        ILogger<LoginViewModel>? logger = null)
    {
        _authSessionService = authSessionService;
        _logger = logger ?? NullLogger<LoginViewModel>.Instance;

        LoginCommand = new AsyncRelayCommand(
            LoginAsync,
            () => IsLoginEnabled);
    }

    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value))
            {
                ValidateEmail();
                LoginMessage = string.Empty;
                LoginCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                ValidatePassword();
                LoginMessage = string.Empty;
                LoginCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public string EmailError
    {
        get => _emailError;
        set => SetProperty(ref _emailError, value);
    }

    public string PasswordError
    {
        get => _passwordError;
        set => SetProperty(ref _passwordError, value);
    }

    public string LoginMessage
    {
        get => _loginMessage;
        set
        {
            if (SetProperty(ref _loginMessage, value))
                OnPropertyChanged(nameof(LoginMessageColor));
        }
    }

    public Color LoginMessageColor =>
        LoginMessage == "Login successful!"
            ? Colors.Green
            : Colors.Red;

    public bool IsLoginEnabled =>
        string.IsNullOrEmpty(EmailError) &&
        string.IsNullOrEmpty(PasswordError) &&
        !string.IsNullOrWhiteSpace(Email) &&
        !string.IsNullOrWhiteSpace(Password);

    private void ValidateEmail()
    {
        EmailError =
            string.IsNullOrWhiteSpace(Email) ||
            !Regex.IsMatch(
                Email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
                ? "Please enter a valid email address."
                : string.Empty;

        OnPropertyChanged(nameof(IsLoginEnabled));
    }

    private void ValidatePassword()
    {
        PasswordError = Password.Length < 8
            ? "Password must be at least 8 characters."
            : string.Empty;

        OnPropertyChanged(nameof(IsLoginEnabled));
    }

    private async Task LoginAsync()
    {
        if (!IsLoginEnabled)
            return;

        if (Email != ValidEmail || Password != ValidPassword)
        {
            LoginMessage = "Invalid email or password.";
            return;
        }

        try
        {
            // Simulate a 2-second login/loading process.
            await Task.Delay(2000);

            // Generate a demo session token.
            string token = Guid.NewGuid().ToString("N");

            // Store the demo token and its expiry securely for automatic sign-in.
            await _authSessionService.SaveTokenAsync(
                token,
                DateTimeOffset.UtcNow.Add(SessionLifetime));

            // Set success only after the token is saved.
            LoginMessage = "Login successful!";
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Login session could not be saved.");

            LoginMessage =
                "Unable to save your login session. Please try again.";
        }
    }
}
