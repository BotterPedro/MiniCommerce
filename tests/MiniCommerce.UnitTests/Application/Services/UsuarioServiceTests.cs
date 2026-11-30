using MiniCommerce.Application.DTOs;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;
using MiniCommerce.Infrastructure.Services;
using MiniCommerce.UnitTests.Application.Services;

namespace MiniCommerce.UnitTests.Application.Services;

public class UsuarioServiceTests
{
    private static Usuario CriarUsuarioAdmin(string email = "admin@teste.com")
    {
        return new Usuario("Admin", email, "hash", RoleUsuario.Admin);
    }

    private static Usuario CriarUsuarioCliente(string email = "cliente@teste.com")
    {
        return new Usuario("Cliente", email, "hash", RoleUsuario.Cliente);
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoExiste_DeveRetornarUsuario()
    {
        using var context = DbContextFactoryHelper.Criar();
        var usuario = CriarUsuarioCliente();
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);
        var resultado = await service.ObterPorIdAsync(usuario.Id);

        Assert.NotNull(resultado);
        Assert.Equal(usuario.Id, resultado!.Id);
        Assert.Equal("Cliente", resultado.Role);
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoNaoExiste_DeveRetornarNull()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new UsuarioService(context);

        var resultado = await service.ObterPorIdAsync(Guid.NewGuid());

        Assert.Null(resultado);
    }

    [Fact]
    public async Task AtualizarAsync_DeveAlterarNome()
    {
        using var context = DbContextFactoryHelper.Criar();
        var usuario = CriarUsuarioCliente();
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);
        var resultado = await service.AtualizarAsync(usuario.Id, new AtualizarUsuarioDto
        {
            Nome = "Nome Novo"
        });

        Assert.Equal("Nome Novo", resultado.Nome);
    }

    [Fact]
    public async Task AtualizarAsync_QuandoNaoExiste_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new UsuarioService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AtualizarAsync(Guid.NewGuid(), new AtualizarUsuarioDto { Nome = "X" }));
    }

    [Fact]
    public async Task AlterarSenhaAsync_ComSenhaAtualCorreta_DeveAlterar()
    {
        using var context = DbContextFactoryHelper.Criar();
        var hash = BCrypt.Net.BCrypt.HashPassword("senhaatual");
        var usuario = new Usuario("Pedro", "p@teste.com", hash);
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);
        await service.AlterarSenhaAsync(usuario.Id, new AlterarSenhaDto
        {
            SenhaAtual = "senhaatual",
            NovaSenha = "novasenha123"
        });

        var usuarioAtualizado = await context.Usuarios.FindAsync(usuario.Id);
        var senhaValida = BCrypt.Net.BCrypt.Verify("novasenha123", usuarioAtualizado!.SenhaHash);
        Assert.True(senhaValida);
    }

    [Fact]
    public async Task AlterarSenhaAsync_ComSenhaAtualErrada_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var hash = BCrypt.Net.BCrypt.HashPassword("senhaatual");
        var usuario = new Usuario("Pedro", "p@teste.com", hash);
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AlterarSenhaAsync(usuario.Id, new AlterarSenhaDto
            {
                SenhaAtual = "errada",
                NovaSenha = "novasenha123"
            }));
    }

    [Fact]
    public async Task AlterarSenhaAsync_ComNovaSenhaCurta_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var hash = BCrypt.Net.BCrypt.HashPassword("senhaatual");
        var usuario = new Usuario("Pedro", "p@teste.com", hash);
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AlterarSenhaAsync(usuario.Id, new AlterarSenhaDto
            {
                SenhaAtual = "senhaatual",
                NovaSenha = "12345"
            }));
    }

    [Fact]
    public async Task ListarAsync_DeveRetornarTodosOsUsuarios()
    {
        using var context = DbContextFactoryHelper.Criar();
        context.Usuarios.AddRange(
            CriarUsuarioCliente("a@teste.com"),
            CriarUsuarioCliente("b@teste.com"),
            CriarUsuarioAdmin("admin@teste.com"));
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);
        var resultado = await service.ListarAsync();

        Assert.Equal(3, resultado.Count());
    }

    [Fact]
    public async Task AlterarRoleAsync_DeveTransformarClienteEmAdmin()
    {
        using var context = DbContextFactoryHelper.Criar();
        var cliente = CriarUsuarioCliente();
        var admin = CriarUsuarioAdmin();
        context.Usuarios.AddRange(cliente, admin);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);
        var resultado = await service.AlterarRoleAsync(
            cliente.Id,
            admin.Id,
            new AlterarRoleDto { Role = "Admin" });

        Assert.NotNull(resultado);
        Assert.Equal("Admin", resultado!.Role);
    }

    [Fact]
    public async Task AlterarRoleAsync_QuandoEhProprioUsuario_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var admin = CriarUsuarioAdmin();
        context.Usuarios.Add(admin);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AlterarRoleAsync(
                admin.Id,
                admin.Id,
                new AlterarRoleDto { Role = "Cliente" }));

        Assert.Contains("própria", ex.Message);
    }

    [Fact]
    public async Task AlterarRoleAsync_ComRoleInvalida_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var cliente = CriarUsuarioCliente();
        var admin = CriarUsuarioAdmin();
        context.Usuarios.AddRange(cliente, admin);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AlterarRoleAsync(
                cliente.Id,
                admin.Id,
                new AlterarRoleDto { Role = "SuperHeroi" }));
    }

    [Fact]
    public async Task DeletarAsync_DeveRemoverUsuario()
    {
        using var context = DbContextFactoryHelper.Criar();
        var cliente = CriarUsuarioCliente();
        var admin = CriarUsuarioAdmin();
        context.Usuarios.AddRange(cliente, admin);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);
        var resultado = await service.DeletarAsync(cliente.Id, admin.Id);

        Assert.True(resultado);
        var noBanco = await context.Usuarios.FindAsync(cliente.Id);
        Assert.Null(noBanco);
    }

    [Fact]
    public async Task DeletarAsync_QuandoEhProprioUsuario_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var admin = CriarUsuarioAdmin();
        context.Usuarios.Add(admin);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.DeletarAsync(admin.Id, admin.Id));

        Assert.Contains("própria", ex.Message);
    }

    [Fact]
    public async Task DeletarAsync_QuandoNaoExiste_DeveRetornarFalse()
    {
        using var context = DbContextFactoryHelper.Criar();
        var admin = CriarUsuarioAdmin();
        context.Usuarios.Add(admin);
        await context.SaveChangesAsync();

        var service = new UsuarioService(context);
        var resultado = await service.DeletarAsync(Guid.NewGuid(), admin.Id);

        Assert.False(resultado);
    }
}