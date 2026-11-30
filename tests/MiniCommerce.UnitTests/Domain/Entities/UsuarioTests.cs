using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.UnitTests.Domain.Entities;

public class UsuarioTests
{
    [Fact]
    public void Construtor_ComDadosValidos_DeveCriarUsuario()
    {
        var usuario = new Usuario("Pedro Botter", "pedro@teste.com", "hash-aqui");

        Assert.NotEqual(Guid.Empty, usuario.Id);
        Assert.Equal("Pedro Botter", usuario.Nome);
        Assert.Equal("pedro@teste.com", usuario.Email);
        Assert.Equal(RoleUsuario.Cliente, usuario.Role); // padrão
        Assert.True(usuario.CriadoEm <= DateTime.UtcNow);
    }

    [Fact]
    public void Construtor_DeveNormalizarEmail()
    {
        var usuario = new Usuario("Pedro", "  PEDRO@Teste.COM  ", "hash");

        Assert.Equal("pedro@teste.com", usuario.Email);
    }

    [Fact]
    public void Construtor_ComNomeVazio_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Usuario("", "teste@teste.com", "hash"));
    }

    [Fact]
    public void Construtor_ComEmailVazio_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Usuario("Nome", "", "hash"));
    }

    [Fact]
    public void Construtor_ComSenhaHashVazia_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Usuario("Nome", "teste@teste.com", ""));
    }

    [Fact]
    public void Construtor_ComRoleAdmin_DeveCriarComAdmin()
    {
        var usuario = new Usuario("Admin", "admin@teste.com", "hash", RoleUsuario.Admin);

        Assert.Equal(RoleUsuario.Admin, usuario.Role);
        Assert.True(usuario.EhAdmin());
    }

    [Fact]
    public void AtualizarNome_DeveModificarNome()
    {
        var usuario = new Usuario("Antigo", "teste@teste.com", "hash");
        usuario.AtualizarNome("Novo");

        Assert.Equal("Novo", usuario.Nome);
    }

    [Fact]
    public void AtualizarNome_ComNomeVazio_DeveLancarExcecao()
    {
        var usuario = new Usuario("Nome", "teste@teste.com", "hash");

        Assert.Throws<ArgumentException>(() => usuario.AtualizarNome(""));
    }

    [Fact]
    public void TornarAdmin_DeveAlterarRole()
    {
        var usuario = new Usuario("Pedro", "teste@teste.com", "hash");
        usuario.TornarAdmin();

        Assert.Equal(RoleUsuario.Admin, usuario.Role);
    }

    [Fact]
    public void TornarCliente_DeveAlterarRole()
    {
        var usuario = new Usuario("Pedro", "teste@teste.com", "hash", RoleUsuario.Admin);
        usuario.TornarCliente();

        Assert.Equal(RoleUsuario.Cliente, usuario.Role);
    }

    [Fact]
    public void DefinirSenha_DeveModificarHash()
    {
        var usuario = new Usuario("Pedro", "teste@teste.com", "hash-antigo");
        usuario.DefinirSenha("hash-novo");

        Assert.Equal("hash-novo", usuario.SenhaHash);
    }
}