using MiniCommerce.Application.DTOs;

namespace MiniCommerce.Application.Interfaces;

public interface IUsuarioService
{
    Task<UsuarioDto?> ObterPorIdAsync(Guid id);
    Task<UsuarioDto> AtualizarAsync(Guid id, AtualizarUsuarioDto dto);
    Task AlterarSenhaAsync(Guid id, AlterarSenhaDto dto);


    Task<IEnumerable<UsuarioDto>> ListarAsync();
    Task<UsuarioDto?> AlterarRoleAsync(Guid id, Guid adminId, AlterarRoleDto dto);
    Task<bool> DeletarAsync(Guid id, Guid adminId);
}