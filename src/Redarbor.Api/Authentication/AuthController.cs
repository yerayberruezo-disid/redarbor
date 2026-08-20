namespace Redarbor.Api.Authentication;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [AllowAnonymous]
    [HttpPost("token")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<TokenResponse> CreateToken([FromBody] TokenRequest request)
    {
        if (!_tokenService.IsValidCredentials(request.Username, request.Password))
        {
            return Unauthorized();
        }

        return Ok(new TokenResponse(_tokenService.CreateToken(request.Username)));
    }
}

public record TokenRequest(string Username, string Password);

public record TokenResponse(string AccessToken);
