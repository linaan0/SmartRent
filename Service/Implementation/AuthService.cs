using Domain.Dto;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Service.Interface;

namespace Service.Implementation;

public class AuthService(UserManager<User> userManager, ITokenService tokenService) : IAuthService
{
    private const string InvalidLogin = "Invalid email or password.";

    public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim();
        var user = new User
        {
            UserName = email,
            Email = email,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Role = dto.Role
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return AuthResultDto.Failure(result.Errors.Select(e => e.Description).ToArray());

        return AuthResultDto.Success(user, tokenService.CreateToken(user));
    }

    public async Task<AuthResultDto> LoginAsync(LoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email.Trim());
        if (user == null || !user.IsActive || await userManager.IsLockedOutAsync(user))
            return AuthResultDto.Failure(InvalidLogin);

        if (!await userManager.CheckPasswordAsync(user, dto.Password))
        {
            await userManager.AccessFailedAsync(user);
            return AuthResultDto.Failure(InvalidLogin);
        }

        await userManager.ResetAccessFailedCountAsync(user);
        return AuthResultDto.Success(user, tokenService.CreateToken(user));
    }
}
