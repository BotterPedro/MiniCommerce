using System.Net;
using System.Net.Http.Json;
using MiniCommerce.Application.DTOs;

namespace MiniCommerce.IntegrationTests;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Registrar_ComDadosValidos_DeveRetornar200ComToken()
    {
        var dto = new RegistrarUsuarioDto
        {
            Nome = "Novo Usuario",
            Email = $"novo_{Guid.NewGuid()}@teste.com",
            Senha = "senha123"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/registrar", dto);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var token = await response.Content.ReadFromJsonAsync<TokenDto>();
        Assert.NotNull(token);
        Assert.False(string.IsNullOrWhiteSpace(token!.Token));
        Assert.Equal("Cliente", token.Role);
    }

    [Fact]
    public async Task Registrar_ComSenhaCurta_DeveRetornar400()
    {
        var dto = new RegistrarUsuarioDto
        {
            Nome = "Teste",
            Email = $"teste_{Guid.NewGuid()}@teste.com",
            Senha = "123"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/registrar", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_ComCredenciaisValidas_DeveRetornar200()
    {
        var email = $"login_{Guid.NewGuid()}@teste.com";

        await _client.PostAsJsonAsync("/api/auth/registrar", new RegistrarUsuarioDto
        {
            Nome = "Teste Login",
            Email = email,
            Senha = "senha123"
        });

        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = email,
            Senha = "senha123"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_ComSenhaErrada_DeveRetornar401()
    {
        var email = $"loginerrado_{Guid.NewGuid()}@teste.com";

        await _client.PostAsJsonAsync("/api/auth/registrar", new RegistrarUsuarioDto
        {
            Nome = "Teste",
            Email = email,
            Senha = "senha123"
        });

        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = email,
            Senha = "senhaerrada"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}