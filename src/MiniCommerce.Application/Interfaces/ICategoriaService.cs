using MiniCommerce.Application.DTOs;

namespace MiniCommerce.Application.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaDto>> ListarAtivasAsync();
    Task<CategoriaDto?> ObterPorIdAsync(Guid id);
    Task<CategoriaDto?> ObterPorSlugAsync(string slug);
    Task<CategoriaDto> CriarAsync(CriarCategoriaDto dto);
    Task<CategoriaDto?> AtualizarAsync(Guid id, AtualizarCategoriaDto dto);
    Task<bool> DesativarAsync(Guid id);
}