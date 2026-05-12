using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto, [FromQuery] string role = "Customer")
    {
        var token = await _authService.RegisterAsync(dto, role);

        return Created(string.Empty, null);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var token = await _authService.LoginAsync(dto);
        return Ok(token);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        await _authService.ForgotPasswordAsync(dto);
        // Возвращаем Ok всегда, чтобы не раскрывать наличие email в базе
        return Ok(new { message = "Если такой email существует, письмо для сброса отправлено." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var result = await _authService.ResetPasswordAsync(dto);

        if (result.Succeeded)
            return Ok(new { message = "Пароль успешно изменен." });

        return BadRequest(result.Errors);
    }
}
