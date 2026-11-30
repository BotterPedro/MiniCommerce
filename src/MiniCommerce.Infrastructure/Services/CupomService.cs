using Microsoft.EntityFrameworkCore;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.Infrastructure.Services;

public class CupomService : ICupomService
{
    private readonly AppDbContext _context;

    public CupomService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CupomDto>> ListarAsync()
    {
        var cupons = await _context.Cupons
            .AsNoTracking()
            .OrderByDescending(c => c.CriadoEm)
            .ToListAsync();

        return cupons.Select(ToDto);
    }

    public async Task<CupomDto> CriarAsync(CriarCupomDto dto)
    {
        var cupom = new Cupom(
            dto.Codigo,
            dto.Tipo,
            dto.Valor,
            dto.ValorMinimoPedido,
            dto.UsosMaximos,
            dto.ValidadeInicio,
            dto.ValidadeFim);

        var codigoExistente = await _context.Cupons.AnyAsync(c => c.Codigo == cupom.Codigo);
        if (codigoExistente)
            throw new ArgumentException($"Já existe um cupom com o código '{cupom.Codigo}'.");

        _context.Cupons.Add(cupom);
        await _context.SaveChangesAsync();

        return ToDto(cupom);
    }

    public async Task<bool> AlterarStatusAsync(Guid id, bool ativo)
    {
        var cupom = await _context.Cupons.FirstOrDefaultAsync(c => c.Id == id);
        if (cupom is null) return false;

        if (ativo) cupom.Ativar();
        else cupom.Desativar();

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<ValidacaoCupomDto> ValidarAsync(string codigo, decimal subtotal)
    {
        var codigoNormalizado = codigo?.Trim().ToUpperInvariant() ?? string.Empty;

        var cupom = await _context.Cupons
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Codigo == codigoNormalizado);

        if (cupom is null)
            return new ValidacaoCupomDto { Codigo = codigoNormalizado, Valido = false, Mensagem = "Cupom não encontrado." };

        if (!cupom.EhValido(DateTime.UtcNow, subtotal))
            return new ValidacaoCupomDto { Codigo = cupom.Codigo, Valido = false, Mensagem = MotivoInvalido(cupom, subtotal) };

        return new ValidacaoCupomDto
        {
            Codigo = cupom.Codigo,
            Valido = true,
            Desconto = cupom.CalcularDesconto(subtotal)
        };
    }

    internal static string MotivoInvalido(Cupom cupom, decimal subtotal)
    {
        var agora = DateTime.UtcNow;

        if (!cupom.Ativo) return "Cupom inativo.";
        if (cupom.ValidadeInicio.HasValue && agora < cupom.ValidadeInicio.Value) return "Cupom ainda não está válido.";
        if (cupom.ValidadeFim.HasValue && agora > cupom.ValidadeFim.Value) return "Cupom expirado.";
        if (cupom.UsosMaximos.HasValue && cupom.UsosAtuais >= cupom.UsosMaximos.Value) return "Cupom esgotado.";
        if (cupom.ValorMinimoPedido.HasValue && subtotal < cupom.ValorMinimoPedido.Value)
            return $"Pedido mínimo de R$ {cupom.ValorMinimoPedido.Value.ToString("N2", new System.Globalization.CultureInfo("pt-BR"))} para usar este cupom.";

        return "Cupom inválido.";
    }

    private static CupomDto ToDto(Cupom cupom) => new()
    {
        Id = cupom.Id,
        Codigo = cupom.Codigo,
        Tipo = cupom.Tipo.ToString(),
        Valor = cupom.Valor,
        ValorMinimoPedido = cupom.ValorMinimoPedido,
        UsosMaximos = cupom.UsosMaximos,
        UsosAtuais = cupom.UsosAtuais,
        ValidadeInicio = cupom.ValidadeInicio,
        ValidadeFim = cupom.ValidadeFim,
        Ativo = cupom.Ativo,
        CriadoEm = cupom.CriadoEm
    };
}
