using MiniCommerce.Application.DTOs;

namespace MiniCommerce.Application.Interfaces;

public interface ICarrinhoService
{
    Task<CarrinhoDto> ObterAsync(Guid usuarioId);
    Task<CarrinhoDto> AdicionarItemAsync(Guid usuarioId, AdicionarItemCarrinhoDto dto);
    Task<CarrinhoDto> AtualizarItemAsync(Guid usuarioId, Guid produtoId, AtualizarItemCarrinhoDto dto);
    Task<CarrinhoDto> RemoverItemAsync(Guid usuarioId, Guid produtoId);
    Task LimparAsync(Guid usuarioId);
}
