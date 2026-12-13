namespace DtraBackend.Security;

public sealed record BasicAuthOptions(string Username, string Password)
{
    public static BasicAuthOptions FromConfiguration(IConfiguration configuration)
    {
        var username = Environment.GetEnvironmentVariable("DTRA_USER_USERNAME")
                       ?? configuration["Auth:Username"];
        var password = Environment.GetEnvironmentVariable("DTRA_USER_PASSWORD")
                       ?? configuration["Auth:Password"];

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            throw new InvalidOperationException(
                "Set DTRA_USER_USERNAME and DTRA_USER_PASSWORD before starting the backend.");
        }

        return new BasicAuthOptions(username, password);
    }
}
