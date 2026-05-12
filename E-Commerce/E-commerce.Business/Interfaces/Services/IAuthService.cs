using Microsoft.AspNetCore.Identity;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterDto dto, string role);
    Task<string> LoginAsync(LoginDto dto);

    Task ForgotPasswordAsync(ForgotPasswordDto dto);

    Task<IdentityResult> ResetPasswordAsync(ResetPasswordDto dto);
}
