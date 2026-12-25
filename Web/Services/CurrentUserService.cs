using System.Security.Claims;
using Service.Interface;

namespace Service.Implementation;

public class CurrentUserService : ICurrentUserService
{
    // dava pristap do tekovnoto HTTP baranje
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    // HttpContext?.User e najaven korisnik
    // ClaimTypes.NameIdentifier e claim sto go sodrzi id na korisnikot
    public Guid? GetUserId()
    {
        var value = _accessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(value, out var id) ? id : null;
    }
}