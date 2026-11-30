using Microsoft.Extensions.Options;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Settings;
using MiniCommerce.Domain.Enums;
using MiniCommerce.Infrastructure.Services;
using MiniCommerce.UnitTests.Application.Services;

namespace MiniCommerce.UnitTests.Application.Services;

public class AuthServiceTests
{
    private static JwtService CriarJwtService()
    {
        var settings = new JwtSettings
        {
            Secret = "CHAVE-DE-TESTE-COM-MAIS-DE-32-CARACTERES-1234567890",
            Issuer = "MiniCommerce",
            Audience = "MiniCommerceClient",
            ExpiracaoEmHoras = 8
        };

        return new JwtService(Options.Create(settings));
    }

    [Fact]
    public async Task RegistrarAsync_ComDadosValidos_DeveRetornarTokenComRoleCliente()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        var dto = new RegistrarUsuarioDto
        {
            Nome = "Novo Cliente",
            Email = "novo@teste.com",
            Senha = "senha123"
        };

        var resultado = await service.RegistrarAsync(dto);

        Assert.NotNull(resultado);
        Assert.False(string.IsNullOrWhiteSpace(resultado.Token));
        Assert.Equal("Novo Cliente", resultado.Nome);
        Assert.Equal("novo@teste.com", resultado.Email);
        Assert.Equal("Cliente", resultado.Role);
    }

    [Fact]
    public async Task RegistrarAsync_DeveNormalizarEmailParaMinusculo()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        var dto = new RegistrarUsuarioDto
        {
            Nome = "Pedro",
            Email = "  PEDRO@Teste.COM  ",
            Senha = "senha123"
        };

        var resultado = await service.RegistrarAsync(dto);

        Assert.Equal("pedro@teste.com", resultado.Email);
    }

    [Fact]
    public async Task RegistrarAsync_ComEmailDuplicado_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        await service.RegistrarAsync(new RegistrarUsuarioDto
        {
            Nome = "Primeiro",
            Email = "duplicado@teste.com",
            Senha = "senha123"
        });

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RegistrarAsync(new RegistrarUsuarioDto
            {
                Nome = "Segundo",
                Email = "duplicado@teste.com",
                Senha = "outrasenha"
            }));

        Assert.Contains("Já existe", ex.Message);
    }

    [Fact]
    public async Task RegistrarAsync_ComSenhaCurta_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RegistrarAsync(new RegistrarUsuarioDto
            {
                Nome = "Pedro",
                Email = "pedro@teste.com",
                Senha = "12345" 
            }));
    }

    [Fact]
    public async Task RegistrarAsync_ComEmailVazio_DeveLancarExcecao()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RegistrarAsync(new RegistrarUsuarioDto
            {
                Nome = "Pedro",
                Email = "",
                Senha = "senha123"
            }));
    }

    [Fact]
    public async Task LoginAsync_ComCredenciaisValidas_DeveRetornarToken()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        await service.RegistrarAsync(new RegistrarUsuarioDto
        {
            Nome = "Pedro",
            Email = "pedro@teste.com",
            Senha = "senha123"
        });

        var resultado = await service.LoginAsync(new LoginDto
        {
            Email = "pedro@teste.com",
            Senha = "senha123"
        });

        Assert.NotNull(resultado);
        Assert.False(string.IsNullOrWhiteSpace(resultado!.Token));
        Assert.Equal("Pedro", resultado.Nome);
        Assert.Equal("Cliente", resultado.Role);
    }

    [Fact]
    public async Task LoginAsync_ComSenhaErrada_DeveRetornarNull()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        await service.RegistrarAsync(new RegistrarUsuarioDto
        {
            Nome = "Pedro",
            Email = "pedro@teste.com",
            Senha = "senha123"
        });

        var resultado = await service.LoginAsync(new LoginDto
        {
            Email = "pedro@teste.com",
            Senha = "senhaerrada"
        });

        Assert.Null(resultado);
    }

    [Fact]
    public async Task LoginAsync_ComEmailInexistente_DeveRetornarNull()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        var resultado = await service.LoginAsync(new LoginDto
        {
            Email = "naoexiste@teste.com",
            Senha = "senha123"
        });

        Assert.Null(resultado);
    }

    [Fact]
    public async Task LoginAsync_ComEmailVazio_DeveRetornarNull()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        var resultado = await service.LoginAsync(new LoginDto
        {
            Email = "",
            Senha = "senha123"
        });

        Assert.Null(resultado);
    }

    [Fact]
    public async Task LoginAsync_DeveAceitarEmailCaseInsensitive()
    {
        using var context = DbContextFactoryHelper.Criar();
        var service = new AuthService(context, CriarJwtService());

        await service.RegistrarAsync(new RegistrarUsuarioDto
        {
            Nome = "Pedro",
            Email = "pedro@teste.com",
            Senha = "senha123"
        });

        var resultado = await service.LoginAsync(new LoginDto
        {
            Email = "PEDRO@TESTE.COM",
            Senha = "senha123"
        });

        Assert.NotNull(resultado);
    }
}