using Microsoft.EntityFrameworkCore;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.Infrastructure.Services;

public class ProdutoService : IProdutoService
{
    private const int TamanhoPaginaMaximo = 50;

    private readonly AppDbContext _context;

    public ProdutoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginaDto<ProdutoDto>> ListarAsync(Guid? categoriaId, string? busca, int pagina, int tamanhoPagina)
    {
        pagina = Math.Max(pagina, 1);
        tamanhoPagina = Math.Clamp(tamanhoPagina, 1, TamanhoPaginaMaximo);

        var query = _context.Produtos
            .AsNoTracking()
            .Where(p => p.Ativa);

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLower();
            query = query.Where(p => p.Nome.ToLower().Contains(termo));
        }

        var total = await query.CountAsync();

        var produtos = await query
            .OrderBy(p => p.Nome)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

        return new PaginaDto<ProdutoDto>
        {
            Itens = produtos.Select(ToDto),
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            TotalItens = total,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamanhoPagina)
        };
    }

    public async Task<ProdutoDto?> ObterPorIdAsync(Guid id)
    {
        var produto = await _context.Produtos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.Ativa);

        return produto is null ? null : ToDto(produto);
    }

    public async Task<ProdutoDto> CriarAsync(CriarProdutoDto dto)
    {
        await GarantirCategoriaAtivaAsync(dto.CategoriaId);

        var produto = new Produto(dto.Nome, dto.Descricao, dto.Preco, dto.Estoque, dto.CategoriaId, dto.ImagemUrl);

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return ToDto(produto);
    }

    public async Task<ProdutoDto?> AtualizarAsync(Guid id, AtualizarProdutoDto dto)
    {
        var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
        if (produto is null) return null;

        if (produto.CategoriaId != dto.CategoriaId)
            await GarantirCategoriaAtivaAsync(dto.CategoriaId);

        produto.Atualizar(dto.Nome, dto.Descricao, dto.Preco, dto.CategoriaId, dto.ImagemUrl);
        await _context.SaveChangesAsync();

        return ToDto(produto);
    }

    public async Task<ProdutoDto?> AjustarEstoqueAsync(Guid id, AjustarEstoqueDto dto)
    {
        if (dto.Quantidade == 0)
            throw new ArgumentException("Quantidade do ajuste não pode ser zero.");

        var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
        if (produto is null) return null;

        if (dto.Quantidade > 0)
            produto.AumentarEstoque(dto.Quantidade);
        else
            produto.ReduzirEstoque(-dto.Quantidade);

        await _context.SaveChangesAsync();
        return ToDto(produto);
    }

    public async Task<bool> DesativarAsync(Guid id)
    {
        var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
        if (produto is null) return false;

        produto.Desativar();
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task GarantirCategoriaAtivaAsync(Guid categoriaId)
    {
        var existe = await _context.Categorias.AnyAsync(c => c.Id == categoriaId && c.Ativa);
        if (!existe)
            throw new ArgumentException("Categoria não encontrada ou inativa.");
    }

    internal static ProdutoDto ToDto(Produto produto) => new()
    {
        Id = produto.Id,
        Nome = produto.Nome,
        Descricao = produto.Descricao,
        Preco = produto.Preco,
        Estoque = produto.Estoque,
        ImagemUrl = produto.ImagemUrl,
        Ativa = produto.Ativa,
        CategoriaId = produto.CategoriaId,
        CriadoEm = produto.CriadoEm,
        AtualizadoEm = produto.AtualizadoEm
    };
}
