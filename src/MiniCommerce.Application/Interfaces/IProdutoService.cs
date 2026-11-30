using MiniCommerce.Application.DTOs;

namespace MiniCommerce.Application.Interfaces;

public interface IProdutoService
{
    Task<PaginaDto<ProdutoDto>> ListarAsync(Guid? categoriaId, string? busca, int pagina, int tamanhoPagina);
    Task<ProdutoDto?> ObterPorIdAsync(Guid id);
    Task<ProdutoDto> CriarAsync(CriarProdutoDto dto);
    Task<ProdutoDto?> AtualizarAsync(Guid id, AtualizarProdutoDto dto);
    Task<ProdutoDto?> AjustarEstoqueAsync(Guid id, AjustarEstoqueDto dto);
    Task<bool> DesativarAsync(Guid id);
}
