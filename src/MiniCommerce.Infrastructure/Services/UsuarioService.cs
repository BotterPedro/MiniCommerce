using Microsoft.EntityFrameworkCore;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.Infrastructure.Services;

public class UsuarioService : IUsuarioService
{
    private readonly AppDbContext _context;

    public UsuarioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioDto?> ObterPorIdAsync(Guid id)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        return usuario is null ? null : ToDto(usuario);
    }

    public async Task<UsuarioDto> AtualizarAsync(Guid id, AtualizarUsuarioDto dto)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id)
            ?? throw new ArgumentException("Usuário não encontrado.");

        usuario.AtualizarNome(dto.Nome);
        await _context.SaveChangesAsync();

        return ToDto(usuario);
    }

    public async Task AlterarSenhaAsync(Guid id, AlterarSenhaDto dto)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id)
            ?? throw new ArgumentException("Usuário não encontrado.");

        if (string.IsNullOrWhiteSpace(dto.SenhaAtual))
            throw new ArgumentException("Senha atual é obrigatória.");

        if (string.IsNullOrWhiteSpace(dto.NovaSenha) || dto.NovaSenha.Length < 6)
            throw new ArgumentException("Nova senha deve ter pelo menos 6 caracteres.");

        var senhaValida = BCrypt.Net.BCrypt.Verify(dto.SenhaAtual, usuario.SenhaHash);
        if (!senhaValida)
            throw new ArgumentException("Senha atual incorreta.");

        var novoHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
        usuario.DefinirSenha(novoHash);

        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<UsuarioDto>> ListarAsync()
    {
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.Nome)
            .ToListAsync();

        return usuarios.Select(ToDto);
    }

    public async Task<UsuarioDto?> AlterarRoleAsync(Guid id, Guid adminId, AlterarRoleDto dto)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        if (usuario is null) return null;

        if (usuario.Id == adminId)
            throw new ArgumentException("Você não pode alterar a própria role.");

        if (!Enum.TryParse<RoleUsuario>(dto.Role, ignoreCase: true, out var novaRole))
            throw new ArgumentException("Role inválida. Use 'Cliente' ou 'Admin'.");

        switch (novaRole)
        {
            case RoleUsuario.Admin:
                usuario.TornarAdmin();
                break;
            case RoleUsuario.Cliente:
                usuario.TornarCliente();
                break;
        }

        await _context.SaveChangesAsync();
        return ToDto(usuario);
    }

    public async Task<bool> DeletarAsync(Guid id, Guid adminId)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        if (usuario is null) return false;

        if (usuario.Id == adminId)
            throw new ArgumentException("Você não pode deletar sua própria conta por aqui.");

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
        return true;
    }

    private static UsuarioDto ToDto(Usuario usuario) => new()
    {
        Id = usuario.Id,
        Nome = usuario.Nome,
        Email = usuario.Email,
        Role = usuario.Role.ToString(),
        CriadoEm = usuario.CriadoEm
    };
}