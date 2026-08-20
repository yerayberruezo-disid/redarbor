namespace Redarbor.Api.Authentication;

public class AuthenticationOptions
{
    public const string SectionName = "Authentication";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SigningKey { get; set; } = string.Empty;
    public int TokenExpirationMinutes { get; set; }
    public TestUserOptions TestUser { get; set; } = new();
}

public class TestUserOptions
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
