using Domain.Dto;
using Service.Interface;
using Web.Request;
using Web.Response;

namespace Web.Mapper;

public class AuthMapper(IAuthService authService)
{
    public async Task<(AuthResponse? Response, IReadOnlyList<string> Errors)> RegisterAsync(RegisterRequest r)
    {
        var dto = new RegisterDto(r.Email, r.Password, r.FirstName, r.LastName, r.Role!.Value);
        return Map(await authService.RegisterAsync(dto));
    }

    public async Task<(AuthResponse? Response, IReadOnlyList<string> Errors)> LoginAsync(LoginRequest r)
    {
        return Map(await authService.LoginAsync(new LoginDto(r.Email, r.Password)));
    }

    private static (AuthResponse?, IReadOnlyList<string>) Map(AuthResultDto result)
    {
        if (!result.Succeeded) return (null, result.Errors);

        var user = result.User!;
        var response = new AuthResponse(result.Token!.Token, result.Token.ExpiresAt, user.Id,
            user.Email!, user.FirstName, user.LastName, user.Role);
        return (response, result.Errors);
    }
}
