using System.Net;
using System.Net.Http.Json;
using MiniCommerce.Application.DTOs;

namespace MiniCommerce.IntegrationTests;

public class CarrinhoControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public CarrinhoControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_SemToken_DeveRetornar401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/carrinho");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_UsuarioNovo_DeveRetornarCarrinhoVazio()
    {
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        var carrinho = await (await cliente.GetAsync("/api/carrinho")).LerAsync<CarrinhoDto>();

        Assert.Empty(carrinho.Itens);
        Assert.Equal(0m, carrinho.Subtotal);
    }

    [Fact]
    public async Task Post_AdicionarMesmoProdutoDuasVezes_DeveSomarQuantidade()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory, preco: 50m, estoque: 10);
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        await cliente.PostAsJsonAsync("/api/carrinho/itens", new AdicionarItemCarrinhoDto { ProdutoId = produtoId, Quantidade = 2 });
        var response = await cliente.PostAsJsonAsync("/api/carrinho/itens", new AdicionarItemCarrinhoDto { ProdutoId = produtoId, Quantidade = 1 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var carrinho = await response.LerAsync<CarrinhoDto>();
        var item = Assert.Single(carrinho.Itens);
        Assert.Equal(3, item.Quantidade);
        Assert.Equal(150m, carrinho.Subtotal);
    }

    [Fact]
    public async Task Post_AdicionarAlemDoEstoque_DeveRetornar409()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory, estoque: 2);
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        var response = await cliente.PostAsJsonAsync("/api/carrinho/itens", new AdicionarItemCarrinhoDto { ProdutoId = produtoId, Quantidade = 3 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Post_ProdutoInexistente_DeveRetornar404()
    {
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        var response = await cliente.PostAsJsonAsync("/api/carrinho/itens", new AdicionarItemCarrinhoDto { ProdutoId = Guid.NewGuid(), Quantidade = 1 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_QuantidadeZero_DeveRemoverItem()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory);
        using var cliente = await TestData.ClienteLogadoAsync(_factory);
        await cliente.PostAsJsonAsync("/api/carrinho/itens", new AdicionarItemCarrinhoDto { ProdutoId = produtoId, Quantidade = 2 });

        var response = await cliente.PutAsJsonAsync($"/api/carrinho/itens/{produtoId}", new AtualizarItemCarrinhoDto { Quantidade = 0 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty((await response.LerAsync<CarrinhoDto>()).Itens);
    }

    [Fact]
    public async Task Delete_ItemQueNaoEstaNoCarrinho_DeveRetornar404()
    {
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        var response = await cliente.DeleteAsync($"/api/carrinho/itens/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_Limpar_DeveEsvaziarCarrinho()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory);
        using var cliente = await TestData.ClienteLogadoAsync(_factory);
        await cliente.PostAsJsonAsync("/api/carrinho/itens", new AdicionarItemCarrinhoDto { ProdutoId = produtoId, Quantidade = 1 });

        var response = await cliente.DeleteAsync("/api/carrinho");
        var carrinho = await (await cliente.GetAsync("/api/carrinho")).LerAsync<CarrinhoDto>();

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(carrinho.Itens);
    }
}
