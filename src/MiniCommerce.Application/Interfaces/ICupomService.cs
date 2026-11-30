using MiniCommerce.Application.DTOs;

namespace MiniCommerce.Application.Interfaces;

public interface ICupomService
{
    Task<IEnumerable<CupomDto>> ListarAsync();
    Task<CupomDto> CriarAsync(CriarCupomDto dto);
    Task<bool> AlterarStatusAsync(Guid id, bool ativo);
    Task<ValidacaoCupomDto> ValidarAsync(string codigo, decimal subtotal);
}
