namespace Service.Interface;

public interface ICurrentUserService
{
    //id na najaven korisnik ili null ako nikoj ne e najaven
    Guid? GetUserId();
}