using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using MiniCommerce.Application.Settings;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;
using MiniCommerce.Infrastructure.Services;

namespace MiniCommerce.UnitTests.Application.Services;

public class JwtServiceTests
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
    public void GerarToken_DeveRetornarTokenNaoVazio()
    {
        var service = CriarJwtService();
        var usuario = new Usuario("Pedro", "pedro@teste.com", "hash");

        var (token, _) = service.GerarToken(usuario);

        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public void GerarToken_DeveRetornarDataFutura()
    {
        var service = CriarJwtService();
        var usuario = new Usuario("Pedro", "pedro@teste.com", "hash");

        var (_, expiraEm) = service.GerarToken(usuario);

        Assert.True(expiraEm > DateTime.UtcNow);
    }

    [Fact]
    public void GerarToken_DeveIncluirEmailComoClaim()
    {
        var service = CriarJwtService();
        var usuario = new Usuario("Pedro", "pedro@teste.com", "hash");

        var (token, _) = service.GerarToken(usuario);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        var emailClaim = jwt.Claims.FirstOrDefault(c => c.Type == "email");
        Assert.NotNull(emailClaim);
        Assert.Equal("pedro@teste.com", emailClaim.Value);
    }

    [Fact]
    public void GerarToken_DeveIncluirSubjectComIdDoUsuario()
    {
        var service = CriarJwtService();
        var usuario = new Usuario("Pedro", "pedro@teste.com", "hash");

        var (token, _) = service.GerarToken(usuario);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        var subClaim = jwt.Claims.FirstOrDefault(c => c.Type == "sub");
        Assert.NotNull(subClaim);
        Assert.Equal(usuario.Id.ToString(), subClaim.Value);
    }

    [Fact]
    public void GerarToken_QuandoCliente_DeveIncluirClaimDeRoleCliente()
    {
        var service = CriarJwtService();
        var usuario = new Usuario("Pedro", "pedro@teste.com", "hash", RoleUsuario.Cliente);

        var (token, _) = service.GerarToken(usuario);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        var roleClaim = jwt.Claims.FirstOrDefault(c => c.Type.Contains("role"));
        Assert.NotNull(roleClaim);
        Assert.Equal("Cliente", roleClaim.Value);
    }

    [Fact]
    public void GerarToken_QuandoAdmin_DeveIncluirClaimDeRoleAdmin()
    {
        var service = CriarJwtService();
        var usuario = new Usuario("Admin", "admin@teste.com", "hash", RoleUsuario.Admin);

        var (token, _) = service.GerarToken(usuario);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        var roleClaim = jwt.Claims.FirstOrDefault(c => c.Type.Contains("role"));
        Assert.NotNull(roleClaim);
        Assert.Equal("Admin", roleClaim.Value);
    }
}