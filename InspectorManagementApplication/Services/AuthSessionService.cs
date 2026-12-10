
using System.Text.Json;

namespace InspectorManagementApplication.Services;

public class AuthSessionService
{
    private const string TokenKey = "auth_token";

    private DateTimeOffset? _expiresAtUtc;

    private sealed class StoredSession
    {
        public string Token { get; set; } = string.Empty;
        public DateTimeOffset ExpiresAtUtc { get; set; }
    }

    public event EventHandler? SessionChanged;

    public DateTimeOffset? ExpiresAtUtc => _expiresAtUtc;

    public bool HasValidSession =>
        _expiresAtUtc.HasValue &&
        _expiresAtUtc.Value > DateTimeOffset.UtcNow;

    public async Task SaveTokenAsync(
        string token,
        DateTimeOffset expiresAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        if (expiresAtUtc <= DateTimeOffset.UtcNow)
        {
            throw new ArgumentOutOfRangeException(
                nameof(expiresAtUtc),
                "The session expiry must be in the future.");
        }

        StoredSession session = new()
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc
        };

        string serializedSession = JsonSerializer.Serialize(session);
        await SecureStorage.Default.SetAsync(TokenKey, serializedSession);
        UpdateSessionExpiry(expiresAtUtc);
    }

    public async Task<string?> GetValidTokenAsync()
    {
        string? serializedSession =
            await SecureStorage.Default.GetAsync(TokenKey);

        if (string.IsNullOrWhiteSpace(serializedSession))
        {
            UpdateSessionExpiry(null);
            return null;
        }

        StoredSession? session;

        try
        {
            session = JsonSerializer.Deserialize<StoredSession>(
                serializedSession);
        }
        catch (JsonException)
        {
            ClearToken();
            return null;
        }

        if (session == null ||
            string.IsNullOrWhiteSpace(session.Token) ||
            session.ExpiresAtUtc <= DateTimeOffset.UtcNow)
        {
            ClearToken();
            return null;
        }

        UpdateSessionExpiry(session.ExpiresAtUtc);
        return session.Token;
    }

    public void ClearToken()
    {
        bool sessionChanged = _expiresAtUtc.HasValue;
        _expiresAtUtc = null;

        try
        {
            SecureStorage.Default.Remove(TokenKey);
        }
        finally
        {
            if (sessionChanged)
                SessionChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void UpdateSessionExpiry(DateTimeOffset? expiresAtUtc)
    {
        if (_expiresAtUtc == expiresAtUtc)
            return;

        _expiresAtUtc = expiresAtUtc;
        SessionChanged?.Invoke(this, EventArgs.Empty);
    }
}
