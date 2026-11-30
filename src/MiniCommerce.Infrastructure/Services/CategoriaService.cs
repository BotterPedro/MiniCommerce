using Microsoft.EntityFrameworkCore;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.Infrastructure.Services;

public class CategoriaService : ICategoriaService
{
    private readonly AppDbContext _context;

    public CategoriaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoriaDto>> ListarAtivasAsync()
    {
        var categorias = await _context.Categorias
            .AsNoTracking()
            .Where(c => c.Ativa)
            .OrderBy(c => c.Nome)
            .ToListAsync();

        return categorias.Select(ToDto);
    }

    public async Task<CategoriaDto?> ObterPorIdAsync(Guid id)
    {
        var categoria = await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return categoria is null ? null : ToDto(categoria);
    }

    public async Task<CategoriaDto?> ObterPorSlugAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return null;

        var slugNormalizado = slug.Trim().ToLowerInvariant();

        var categoria = await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == slugNormalizado);

        return categoria is null ? null : ToDto(categoria);
    }

    public async Task<CategoriaDto> CriarAsync(CriarCategoriaDto dto)
    {
        var categoria = new Categoria(dto.Nome, dto.Slug);

        var slugExistente = await _context.Categorias
            .AnyAsync(c => c.Slug == categoria.Slug);

        if (slugExistente)
            throw new ArgumentException($"Já existe uma categoria com o slug '{categoria.Slug}'.");

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        return ToDto(categoria);
    }

    public async Task<CategoriaDto?> AtualizarAsync(Guid id, AtualizarCategoriaDto dto)
    {
        var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
        if (categoria is null) return null;

        var slugAntigo = categoria.Slug;
        categoria.Atualizar(dto.Nome, dto.Slug);

        if (categoria.Slug != slugAntigo)
        {
            var slugExistente = await _context.Categorias
                .AnyAsync(c => c.Slug == categoria.Slug && c.Id != id);

            if (slugExistente)
                throw new ArgumentException($"Já existe uma categoria com o slug '{categoria.Slug}'.");
        }

        await _context.SaveChangesAsync();
        return ToDto(categoria);
    }

    public async Task<bool> DesativarAsync(Guid id)
    {
        var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
        if (categoria is null) return false;

        categoria.Desativar();
        await _context.SaveChangesAsync();
        return true;
    }

    private static CategoriaDto ToDto(Categoria categoria) => new()
    {
        Id = categoria.Id,
        Nome = categoria.Nome,
        Slug = categoria.Slug,
        Ativa = categoria.Ativa,
        CriadaEm = categoria.CriadaEm
    };
}