using System.Diagnostics.CodeAnalysis;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _config;

    private readonly IEmailService _emailService;

    public AuthService(
        UserManager<AppUser> userManager,
        IConfiguration config,
        IEmailService emailService
    )
    {
        _userManager = userManager;
        _config = config;
        _emailService = emailService;
    }

    public async Task<string> RegisterAsync(RegisterDto dto, string role)
    {
        var user = new AppUser { UserName = dto.UserName, Email = dto.Email };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

        var allowedRoles = new[] { "Admin", "Customer" };

        if (!allowedRoles.Contains(role))
            role = "Customer";

        await _userManager.AddToRoleAsync(user, role);

        // return await GenerateJwtToken(user);
        return true.ToString();
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            throw new Exception("Invalid email or password");

        return await GenerateJwtToken(user);
    }

    private async Task<string> GenerateJwtToken(AppUser user)
    {
        var jwt = _config.GetSection("Jwt");

        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, roles.First()),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]));

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(int.Parse(jwt["ExpireDays"])),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return;

        // Генерируем 6-значный код вместо длинной ссылки
        // "Email" — это встроенный провайдер, который выдает цифры
        var code = await _userManager.GenerateTwoFactorTokenAsync(user, "Email");

        // Отправляем в письме только код
        string htmlMessage =
            $@"
        <h1>Сброс пароля</h1>
        <p>Ваш код подтверждения для смены пароля:</p>
        <h2 style='color: blue;'>{code}</h2>
        <p>Введите этот код в приложении.</p>";

        await _emailService.SendEmailAsync(user.Email, "Код сброса пароля", htmlMessage);
    }

    public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Description = "User not found" });

        // 1. Проверяем короткий код
        var isValid = await _userManager.VerifyTwoFactorTokenAsync(user, "Email", dto.Token);

        if (!isValid)
        {
            return IdentityResult.Failed(
                new IdentityError { Description = "Неверный или просроченный код." }
            );
        }

        // 2. Если код верный — меняем пароль
        // Удаляем старый пароль и ставим новый
        await _userManager.RemovePasswordAsync(user);
        var result = await _userManager.AddPasswordAsync(user, dto.NewPassword);

        return result;
    }
}
