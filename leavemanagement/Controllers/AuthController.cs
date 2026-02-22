using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;
    private readonly IAuthRepository _authRepository;

    public AuthController(IAuthService service, IAuthRepository authRepository)
    {
        _service = service;
        _authRepository = authRepository;
    }

    // ✅ REGISTER
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterModel model)
    {
        try
        {
            var result = await _service.Register(model);
            if (result == "User already exists")
                return BadRequest(new { message = result });

            return Ok(new { message = "User registered successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // ✅ LOGIN - userId aur name bhi return karo
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginModel model)
    {
        try
        {
            var token = await _service.Login(model);
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Invalid email or password" });

            // ✅ User DB se fetch karo taaki userId aur name mile
            var user = await _authRepository.GetUserByEmail(model.Email);

            return Ok(new
            {
                token,
                userId = user!.Id,
                name = user!.Name
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // ✅ PROTECTED ROUTE
    [Authorize]
    [HttpGet("secure")]
    public IActionResult SecureData()
    {
        return Ok(new { message = "This is protected data" });
    }
}