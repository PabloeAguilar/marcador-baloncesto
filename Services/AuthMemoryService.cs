namespace marcador_baloncesto.Services;

public sealed class AuthMemoryService
{
    // In-memory only. It resets when the app/process restarts.
    private string _password = "admin";

    public bool IsAuthenticated { get; private set; }

    public bool Authenticate(string password)
    {
        IsAuthenticated = password == _password;
        return IsAuthenticated;
    }

    public bool ChangePassword(string currentPassword, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword))
        {
            return false;
        }

        if (currentPassword != _password)
        {
            return false;
        }

        _password = newPassword;
        IsAuthenticated = true;
        return true;
    }

    public void Logout()
    {
        IsAuthenticated = false;
    }
}
