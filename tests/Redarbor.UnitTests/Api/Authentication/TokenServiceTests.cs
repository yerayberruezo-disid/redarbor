namespace Redarbor.UnitTests.Api.Authentication;

public class TokenServiceTests
{
    [Fact]
    public void CreateToken_generates_a_jwt_with_expected_values()
    {
        var service = new TokenService(Options.Create(new AuthenticationOptions
        {
            Issuer = "Redarbor.Api",
            Audience = "Redarbor.Client",
            SigningKey = "development-signing-key-for-redarbor-api",
            TokenExpirationMinutes = 60,
            TestUser = new TestUserOptions
            {
                Username = "test",
                Password = "test"
            }
        }));

        var token = service.CreateToken("test");
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.Issuer.Should().Be("Redarbor.Api");
        jwt.Audiences.Should().Contain("Redarbor.Client");
        jwt.Subject.Should().Be("test");
        jwt.ValidTo.Should().BeAfter(DateTime.UtcNow);
    }
}
