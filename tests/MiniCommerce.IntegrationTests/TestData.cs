using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.IntegrationTests;

/// <summary>
/// Atalhos para montar cenários nos testes de integração: usuários logados, produtos e cupons.
/// </summary>
public static class TestData
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task<HttpClient> ClienteLogadoAsync(CustomWebApplicationFactory factory)
        => await LogarNovoUsuarioAsync(factory, RoleUsuario.Cliente);

    public static async Task<HttpClient> AdminLogadoAsync(CustomWebApplicationFactory factory)
        => await LogarNovoUsuarioAsync(factory, RoleUsuario.Admin);

    private static async Task<HttpClient> LogarNovoUsuarioAsync(CustomWebApplicationFactory factory, RoleUsuario role)
    {
        var email = $"{role.ToString().ToLower()}_{Guid.NewGuid()}@teste.com";

        using (var scope = factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Usuarios.Add(new Usuario($"{role} Teste", email, BCrypt.Net.BCrypt.HashPassword("senha123"), role));
            await context.SaveChangesAsync();
        }

        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto { Email = email, Senha = "senha123" });
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<TokenDto>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.Token);
        return client;
    }

    public static async Task<Guid> CriarCategoriaAsync(CustomWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var categoria = new Categoria($"Categoria {Guid.NewGuid():N}");
        context.Categorias.Add(categoria);
        await context.SaveChangesAsync();
        return categoria.Id;
    }

    public static async Task<Guid> CriarProdutoAsync(
        CustomWebApplicationFactory factory, decimal preco = 100m, int estoque = 10, string? nome = null, Guid? categoriaId = null)
    {
        var categoria = categoriaId ?? await CriarCategoriaAsync(factory);

        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var produto = new Produto(nome ?? $"Produto {Guid.NewGuid():N}", "Descrição", preco, estoque, categoria);
        context.Produtos.Add(produto);
        await context.SaveChangesAsync();
        return produto.Id;
    }

    public static async Task<string> CriarCupomAsync(
        CustomWebApplicationFactory factory, TipoDescontoCupom tipo, decimal valor, decimal? valorMinimo = null, int? usosMaximos = null)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var codigo = $"CUPOM{Guid.NewGuid().ToString("N")[..8]}".ToUpperInvariant();
        context.Cupons.Add(new Cupom(codigo, tipo, valor, valorMinimo, usosMaximos));
        await context.SaveChangesAsync();
        return codigo;
    }

    public static async Task<int> EstoqueDoProdutoAsync(CustomWebApplicationFactory factory, Guid produtoId)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return (await context.Produtos.FindAsync(produtoId))!.Estoque;
    }

    public static async Task<T> LerAsync<T>(this HttpResponseMessage response)
        => (await response.Content.ReadFromJsonAsync<T>(Json))!;
}
