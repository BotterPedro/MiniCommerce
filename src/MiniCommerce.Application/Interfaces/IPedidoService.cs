using MiniCommerce.Application.DTOs;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.Application.Interfaces;

public interface IPedidoService
{
    Task<PedidoDto> CheckoutAsync(Guid usuarioId, CheckoutDto dto);
    Task<IEnumerable<PedidoDto>> ListarDoUsuarioAsync(Guid usuarioId);
    Task<IEnumerable<PedidoDto>> ListarTodosAsync(StatusPedido? status);
    Task<PedidoDto?> ObterAsync(Guid id, Guid usuarioId, bool ehAdmin);
    Task<PedidoDto?> CancelarAsync(Guid id, Guid usuarioId, bool ehAdmin);
    Task<PedidoDto?> AvancarStatusAsync(Guid id, StatusPedido novoStatus);
}
