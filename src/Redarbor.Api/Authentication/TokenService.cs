namespace Redarbor.Api.Authentication;

public class TokenService
{
    private readonly AuthenticationOptions _options;

    public TokenService(IOptions<AuthenticationOptions> options)
    {
        _options = options.Value;
    }

    public bool IsValidCredentials(string username, string password)
    {
        return username == _options.TestUser.Username &&
               password == _options.TestUser.Password;
    }

    public string CreateToken(string username)
    {
        var now = DateTime.UtcNow;
        var tokenDescriptor = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.UniqueName, username)
            },
            notBefore: now,
            expires: now.AddMinutes(_options.TokenExpirationMinutes),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(GetSigningKeyBytes(_options.SigningKey)),
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }

    public static byte[] GetSigningKeyBytes(string signingKey)
    {
        return Encoding.UTF8.GetBytes(signingKey);
    }
}
