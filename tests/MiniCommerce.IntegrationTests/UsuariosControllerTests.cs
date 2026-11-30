using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.IntegrationTests;

public class UsuariosControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public UsuariosControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient ClienteAutenticado(string token)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private async Task<string> CriarClienteELogarAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var email = $"cliente_{Guid.NewGuid()}@teste.com";
        var usuario = new Usuario("Cliente Teste", email,
            BCrypt.Net.BCrypt.HashPassword("senha123"), RoleUsuario.Cliente);
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        return await FazerLoginAsync(email, "senha123");
    }

    private async Task<string> CriarAdminELogarAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var email = $"admin_{Guid.NewGuid()}@teste.com";
        var usuario = new Usuario("Admin Teste", email,
            BCrypt.Net.BCrypt.HashPassword("admin123"), RoleUsuario.Admin);
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        return await FazerLoginAsync(email, "admin123");
    }

    private async Task<string> FazerLoginAsync(string email, string senha)
    {
        using var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = email,
            Senha = senha
        });
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<TokenDto>();
        return token!.Token;
    }

    [Fact]
    public async Task Get_Listar_QuandoSemToken_DeveRetornar401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/usuarios");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Listar_QuandoCliente_DeveRetornar403()
    {
        var token = await CriarClienteELogarAsync();
        using var client = ClienteAutenticado(token);

        var response = await client.GetAsync("/api/usuarios");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Listar_QuandoAdmin_DeveRetornar200()
    {
        var token = await CriarAdminELogarAsync();
        using var client = ClienteAutenticado(token);

        var response = await client.GetAsync("/api/usuarios");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var usuarios = await response.Content.ReadFromJsonAsync<List<UsuarioDto>>();
        Assert.NotNull(usuarios);
    }

    [Fact]
    public async Task Get_Me_QuandoCliente_DeveRetornar200()
    {
        var token = await CriarClienteELogarAsync();
        using var client = ClienteAutenticado(token);

        var response = await client.GetAsync("/api/usuarios/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var usuario = await response.Content.ReadFromJsonAsync<UsuarioDto>();
        Assert.NotNull(usuario);
        Assert.Equal("Cliente", usuario!.Role);
    }

    [Fact]
    public async Task Put_Me_DeveAtualizarNome()
    {
        var token = await CriarClienteELogarAsync();
        using var client = ClienteAutenticado(token);

        var response = await client.PutAsJsonAsync("/api/usuarios/me",
            new AtualizarUsuarioDto { Nome = "Nome Atualizado" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var usuario = await response.Content.ReadFromJsonAsync<UsuarioDto>();
        Assert.Equal("Nome Atualizado", usuario!.Nome);
    }

    [Fact]
    public async Task Put_Me_Senha_ComSenhaAtualCorreta_DeveRetornar204()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var email = $"senha_{Guid.NewGuid()}@teste.com";
        var usuario = new Usuario("Teste", email,
            BCrypt.Net.BCrypt.HashPassword("senhaatual"), RoleUsuario.Cliente);
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        var token = await FazerLoginAsync(email, "senhaatual");
        using var client = ClienteAutenticado(token);

        var response = await client.PutAsJsonAsync("/api/usuarios/me/senha",
            new AlterarSenhaDto { SenhaAtual = "senhaatual", NovaSenha = "novasenha123" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Put_Me_Senha_ComSenhaAtualErrada_DeveRetornar400()
    {
        var token = await CriarClienteELogarAsync();
        using var client = ClienteAutenticado(token);

        var response = await client.PutAsJsonAsync("/api/usuarios/me/senha",
            new AlterarSenhaDto { SenhaAtual = "errada", NovaSenha = "novasenha123" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_QuandoCliente_DeveRetornar403()
    {
        var token = await CriarClienteELogarAsync();
        using var client = ClienteAutenticado(token);

        var response = await client.DeleteAsync($"/api/usuarios/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Put_Role_QuandoAdmin_DeveAlterarParaAdmin()
    {
        var adminToken = await CriarAdminELogarAsync();

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var cliente = new Usuario("Vira Admin", $"viraadmin_{Guid.NewGuid()}@teste.com",
            BCrypt.Net.BCrypt.HashPassword("senha123"), RoleUsuario.Cliente);
        context.Usuarios.Add(cliente);
        await context.SaveChangesAsync();

        using var client = ClienteAutenticado(adminToken);
        var response = await client.PutAsJsonAsync(
            $"/api/usuarios/{cliente.Id}/role",
            new AlterarRoleDto { Role = "Admin" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var usuario = await response.Content.ReadFromJsonAsync<UsuarioDto>();
        Assert.Equal("Admin", usuario!.Role);
    }

    [Fact]
    public async Task Put_Role_QuandoAdminTentaRebaixarASiMesmo_DeveRetornar400()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var admin = new Usuario("Admin", $"autorebaixa_{Guid.NewGuid()}@teste.com",
            BCrypt.Net.BCrypt.HashPassword("admin123"), RoleUsuario.Admin);
        context.Usuarios.Add(admin);
        await context.SaveChangesAsync();

        var adminToken = await FazerLoginAsync(admin.Email, "admin123");
        using var client = ClienteAutenticado(adminToken);

        var response = await client.PutAsJsonAsync(
            $"/api/usuarios/{admin.Id}/role",
            new AlterarRoleDto { Role = "Cliente" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}