using Domain.Dto;
using Domain.Entities;

namespace Service.Interface;

public interface ITokenService
{
    TokenDto CreateToken(User user);
}
