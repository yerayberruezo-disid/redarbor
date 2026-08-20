namespace Redarbor.UnitTests.Api.Authentication;

public class AuthControllerTests
{
    [Fact]
    public void Valid_credentials_return_access_token()
    {
        var controller = new AuthController(CreateTokenService());

        var result = controller.CreateToken(new TokenRequest("test", "test"));

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<TokenResponse>().Subject;
        response.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Invalid_credentials_return_unauthorized()
    {
        var controller = new AuthController(CreateTokenService());

        var result = controller.CreateToken(new TokenRequest("test", "invalid"));

        result.Result.Should().BeOfType<UnauthorizedResult>();
    }

    private static TokenService CreateTokenService()
    {
        return new TokenService(Options.Create(new AuthenticationOptions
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
    }
}
