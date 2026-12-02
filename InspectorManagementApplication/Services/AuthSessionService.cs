
namespace InspectorManagementApplication.Services;

public class AuthSessionService
{
    private const string TokenKey = "auth_token";

    // Store the authentication token securely.
    public Task SaveTokenAsync(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        return SecureStorage.Default.SetAsync(TokenKey, token);
    }

    // Retrieve the saved authentication token.
    public Task<string?> GetTokenAsync()
    {
        return SecureStorage.Default.GetAsync(TokenKey);
    }

    // Remove the saved token during logout.
    public void ClearToken()
    {
        SecureStorage.Default.Remove(TokenKey);
    }
}
