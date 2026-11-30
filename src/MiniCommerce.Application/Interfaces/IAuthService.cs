using MiniCommerce.Application.DTOs;

namespace MiniCommerce.Application.Interfaces;

public interface IAuthService
{
    Task<TokenDto> RegistrarAsync(RegistrarUsuarioDto dto);
    Task<TokenDto?> LoginAsync(LoginDto dto);
}