using Microsoft.EntityFrameworkCore;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.Infrastructure.Services;

public class CarrinhoService : ICarrinhoService
{
    private readonly AppDbContext _context;

    public CarrinhoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CarrinhoDto> ObterAsync(Guid usuarioId)
    {
        var carrinho = await _context.Carrinhos
            .AsNoTracking()
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

        return await MontarDtoAsync(carrinho);
    }

    public async Task<CarrinhoDto> AdicionarItemAsync(Guid usuarioId, AdicionarItemCarrinhoDto dto)
    {
        if (dto.Quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva.");

        var produto = await ObterProdutoAtivoAsync(dto.ProdutoId);
        var carrinho = await ObterOuCriarCarrinhoAsync(usuarioId);

        var quantidadeNoCarrinho = carrinho.Itens
            .FirstOrDefault(i => i.ProdutoId == produto.Id)?.Quantidade ?? 0;

        GarantirEstoque(produto, quantidadeNoCarrinho + dto.Quantidade);

        carrinho.AdicionarItem(produto.Id, dto.Quantidade);
        MarcarItensNovosComoAdicionados(carrinho);

        await _context.SaveChangesAsync();
        return await MontarDtoAsync(carrinho);
    }

    public async Task<CarrinhoDto> AtualizarItemAsync(Guid usuarioId, Guid produtoId, AtualizarItemCarrinhoDto dto)
    {
        if (dto.Quantidade < 0)
            throw new ArgumentException("Quantidade não pode ser negativa.");

        var carrinho = await ObterCarrinhoComItemAsync(usuarioId, produtoId);

        if (dto.Quantidade > 0)
        {
            var produto = await ObterProdutoAtivoAsync(produtoId);
            GarantirEstoque(produto, dto.Quantidade);
        }

        carrinho.AtualizarQuantidade(produtoId, dto.Quantidade);

        await _context.SaveChangesAsync();
        return await MontarDtoAsync(carrinho);
    }

    public async Task<CarrinhoDto> RemoverItemAsync(Guid usuarioId, Guid produtoId)
    {
        var carrinho = await ObterCarrinhoComItemAsync(usuarioId, produtoId);

        carrinho.RemoverItem(produtoId);

        await _context.SaveChangesAsync();
        return await MontarDtoAsync(carrinho);
    }

    public async Task LimparAsync(Guid usuarioId)
    {
        var carrinho = await _context.Carrinhos
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

        if (carrinho is null || carrinho.EstaVazio()) return;

        carrinho.Limpar();
        await _context.SaveChangesAsync();
    }

    private async Task<Carrinho> ObterOuCriarCarrinhoAsync(Guid usuarioId)
    {
        var carrinho = await _context.Carrinhos
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

        if (carrinho is not null) return carrinho;

        carrinho = new Carrinho(usuarioId);
        _context.Carrinhos.Add(carrinho);
        return carrinho;
    }

    private async Task<Carrinho> ObterCarrinhoComItemAsync(Guid usuarioId, Guid produtoId)
    {
        var carrinho = await _context.Carrinhos
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

        if (carrinho is null || carrinho.Itens.All(i => i.ProdutoId != produtoId))
            throw new KeyNotFoundException("Produto não está no carrinho.");

        return carrinho;
    }

    private async Task<Produto> ObterProdutoAtivoAsync(Guid produtoId)
    {
        return await _context.Produtos.FirstOrDefaultAsync(p => p.Id == produtoId && p.Ativa)
            ?? throw new KeyNotFoundException("Produto não encontrado.");
    }

    private static void GarantirEstoque(Produto produto, int quantidadeDesejada)
    {
        if (!produto.TemEstoquePara(quantidadeDesejada))
            throw new InvalidOperationException(
                $"Estoque insuficiente para '{produto.Nome}'. Disponível: {produto.Estoque}.");
    }

    // Os itens do carrinho já nascem com Id (Guid) preenchido pelo domínio. Quando são
    // descobertos pela navegação, o EF os trataria como existentes (Modified), então
    // marcamos explicitamente os itens ainda não rastreados como novos.
    private void MarcarItensNovosComoAdicionados(Carrinho carrinho)
    {
        foreach (var item in carrinho.Itens)
        {
            var entry = _context.Entry(item);
            if (entry.State == EntityState.Detached)
                entry.State = EntityState.Added;
        }
    }

    private async Task<CarrinhoDto> MontarDtoAsync(Carrinho? carrinho)
    {
        if (carrinho is null || carrinho.EstaVazio())
            return new CarrinhoDto();

        var produtoIds = carrinho.Itens.Select(i => i.ProdutoId).ToList();

        var produtos = await _context.Produtos
            .AsNoTracking()
            .Where(p => produtoIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var itens = carrinho.Itens
            .Where(i => produtos.ContainsKey(i.ProdutoId))
            .Select(i =>
            {
                var produto = produtos[i.ProdutoId];
                return new CarrinhoItemDto
                {
                    ProdutoId = produto.Id,
                    NomeProduto = produto.Nome,
                    PrecoUnitario = produto.Preco,
                    Quantidade = i.Quantidade,
                    Subtotal = produto.Preco * i.Quantidade
                };
            })
            .ToList();

        return new CarrinhoDto
        {
            Itens = itens,
            TotalItens = itens.Sum(i => i.Quantidade),
            Subtotal = itens.Sum(i => i.Subtotal)
        };
    }
}
