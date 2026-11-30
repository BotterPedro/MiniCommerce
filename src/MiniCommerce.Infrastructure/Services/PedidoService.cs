using Microsoft.EntityFrameworkCore;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.Infrastructure.Services;

public class PedidoService : IPedidoService
{
    private readonly AppDbContext _context;

    public PedidoService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Transforma o carrinho do usuário em um pedido: valida estoque, aplica o cupom,
    /// baixa o estoque e esvazia o carrinho. Tudo é gravado em um único SaveChanges,
    /// então no banco relacional a operação é atômica.
    /// </summary>
    public async Task<PedidoDto> CheckoutAsync(Guid usuarioId, CheckoutDto dto)
    {
        var carrinho = await _context.Carrinhos
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

        if (carrinho is null || carrinho.EstaVazio())
            throw new InvalidOperationException("O carrinho está vazio.");

        var produtoIds = carrinho.Itens.Select(i => i.ProdutoId).ToList();
        var produtos = await _context.Produtos
            .Where(p => produtoIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var itensPedido = new List<PedidoItem>();

        foreach (var item in carrinho.Itens)
        {
            if (!produtos.TryGetValue(item.ProdutoId, out var produto) || !produto.Ativa)
                throw new InvalidOperationException("Um dos produtos do carrinho não está mais disponível.");

            produto.ReduzirEstoque(item.Quantidade);
            itensPedido.Add(new PedidoItem(produto.Id, produto.Nome, produto.Preco, item.Quantidade));
        }

        var subtotal = itensPedido.Sum(i => i.Subtotal);
        var desconto = 0m;
        Cupom? cupom = null;

        if (!string.IsNullOrWhiteSpace(dto.CodigoCupom))
        {
            var codigo = dto.CodigoCupom.Trim().ToUpperInvariant();
            cupom = await _context.Cupons.FirstOrDefaultAsync(c => c.Codigo == codigo)
                ?? throw new ArgumentException("Cupom não encontrado.");

            if (!cupom.EhValido(DateTime.UtcNow, subtotal))
                throw new InvalidOperationException(CupomService.MotivoInvalido(cupom, subtotal));

            desconto = cupom.CalcularDesconto(subtotal);
            cupom.RegistrarUso();
        }

        var pedido = new Pedido(usuarioId, itensPedido, subtotal, desconto, cupom?.Id, cupom?.Codigo);
        _context.Pedidos.Add(pedido);

        carrinho.Limpar();

        await _context.SaveChangesAsync();
        return ToDto(pedido);
    }

    public async Task<IEnumerable<PedidoDto>> ListarDoUsuarioAsync(Guid usuarioId)
    {
        var pedidos = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Itens)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.CriadoEm)
            .ToListAsync();

        return pedidos.Select(ToDto);
    }

    public async Task<IEnumerable<PedidoDto>> ListarTodosAsync(StatusPedido? status)
    {
        var query = _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Itens)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        var pedidos = await query
            .OrderByDescending(p => p.CriadoEm)
            .ToListAsync();

        return pedidos.Select(ToDto);
    }

    public async Task<PedidoDto?> ObterAsync(Guid id, Guid usuarioId, bool ehAdmin)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);

        // Para quem não é admin, pedido de outra pessoa é tratado como inexistente.
        if (pedido is null || (!ehAdmin && pedido.UsuarioId != usuarioId))
            return null;

        return ToDto(pedido);
    }

    public async Task<PedidoDto?> CancelarAsync(Guid id, Guid usuarioId, bool ehAdmin)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null || (!ehAdmin && pedido.UsuarioId != usuarioId))
            return null;

        if (pedido.Status == StatusPedido.Cancelado)
            return ToDto(pedido);

        if (!ehAdmin && pedido.Status != StatusPedido.Pendente)
            throw new InvalidOperationException("Só é possível cancelar pedidos que ainda não foram pagos.");

        pedido.Cancelar();
        await DevolverEstoqueAsync(pedido);

        await _context.SaveChangesAsync();
        return ToDto(pedido);
    }

    public async Task<PedidoDto?> AvancarStatusAsync(Guid id, StatusPedido novoStatus)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null) return null;

        switch (novoStatus)
        {
            case StatusPedido.Pago:
                pedido.MarcarComoPago();
                break;
            case StatusPedido.Enviado:
                pedido.MarcarComoEnviado();
                break;
            case StatusPedido.Entregue:
                pedido.MarcarComoEntregue();
                break;
            default:
                throw new ArgumentException($"Status '{novoStatus}' não pode ser definido por esta operação.");
        }

        await _context.SaveChangesAsync();
        return ToDto(pedido);
    }

    private async Task DevolverEstoqueAsync(Pedido pedido)
    {
        var produtoIds = pedido.Itens.Select(i => i.ProdutoId).ToList();
        var produtos = await _context.Produtos
            .Where(p => produtoIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        foreach (var item in pedido.Itens)
        {
            if (produtos.TryGetValue(item.ProdutoId, out var produto))
                produto.AumentarEstoque(item.Quantidade);
        }
    }

    private static PedidoDto ToDto(Pedido pedido) => new()
    {
        Id = pedido.Id,
        Numero = pedido.Numero,
        UsuarioId = pedido.UsuarioId,
        Status = pedido.Status.ToString(),
        Subtotal = pedido.Subtotal,
        Desconto = pedido.Desconto,
        Total = pedido.Total,
        CodigoCupom = pedido.CodigoCupom,
        CriadoEm = pedido.CriadoEm,
        PagoEm = pedido.PagoEm,
        EnviadoEm = pedido.EnviadoEm,
        EntregueEm = pedido.EntregueEm,
        CanceladoEm = pedido.CanceladoEm,
        Itens = pedido.Itens.Select(i => new PedidoItemDto
        {
            ProdutoId = i.ProdutoId,
            NomeProduto = i.NomeProduto,
            PrecoUnitario = i.PrecoUnitario,
            Quantidade = i.Quantidade,
            Subtotal = i.Subtotal
        }).ToList()
    };
}
