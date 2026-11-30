using System.Net;
using System.Net.Http.Json;
using MiniCommerce.Application.DTOs;

namespace MiniCommerce.IntegrationTests;

public class ProdutosControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ProdutosControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Listar_SemToken_DeveFiltrarPorCategoriaEBusca()
    {
        var categoria = await TestData.CriarCategoriaAsync(_factory);
        await TestData.CriarProdutoAsync(_factory, nome: "Teclado Mecânico", categoriaId: categoria);
        await TestData.CriarProdutoAsync(_factory, nome: "Mouse Gamer", categoriaId: categoria);
        await TestData.CriarProdutoAsync(_factory, nome: "Teclado de Outra Categoria");

        using var client = _factory.CreateClient();
        var response = await client.GetAsync($"/api/produtos?categoriaId={categoria}&busca=teclado");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var pagina = await response.LerAsync<PaginaDto<ProdutoDto>>();
        var produto = Assert.Single(pagina.Itens);
        Assert.Equal("Teclado Mecânico", produto.Nome);
        Assert.Equal(1, pagina.TotalItens);
    }

    [Fact]
    public async Task Get_Listar_DevePaginar()
    {
        var categoria = await TestData.CriarCategoriaAsync(_factory);
        for (var i = 1; i <= 3; i++)
            await TestData.CriarProdutoAsync(_factory, nome: $"Item {i}", categoriaId: categoria);

        using var client = _factory.CreateClient();
        var response = await client.GetAsync($"/api/produtos?categoriaId={categoria}&pagina=2&tamanhoPagina=2");

        var pagina = await response.LerAsync<PaginaDto<ProdutoDto>>();
        Assert.Equal(3, pagina.TotalItens);
        Assert.Equal(2, pagina.TotalPaginas);
        Assert.Equal("Item 3", Assert.Single(pagina.Itens).Nome);
    }

    [Fact]
    public async Task Post_Criar_ComoAdmin_DeveRetornar201()
    {
        var categoria = await TestData.CriarCategoriaAsync(_factory);
        using var admin = await TestData.AdminLogadoAsync(_factory);

        var response = await admin.PostAsJsonAsync("/api/produtos", new CriarProdutoDto
        {
            Nome = "Monitor 27\"",
            Descricao = "IPS 144Hz",
            Preco = 1499.90m,
            Estoque = 5,
            CategoriaId = categoria
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var produto = await response.LerAsync<ProdutoDto>();
        Assert.Equal(1499.90m, produto.Preco);
    }

    [Fact]
    public async Task Post_Criar_ComoCliente_DeveRetornar403()
    {
        var categoria = await TestData.CriarCategoriaAsync(_factory);
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        var response = await cliente.PostAsJsonAsync("/api/produtos", new CriarProdutoDto
        {
            Nome = "Produto", Preco = 10m, Estoque = 1, CategoriaId = categoria
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_Criar_ComCategoriaInexistente_DeveRetornar400()
    {
        using var admin = await TestData.AdminLogadoAsync(_factory);

        var response = await admin.PostAsJsonAsync("/api/produtos", new CriarProdutoDto
        {
            Nome = "Produto", Preco = 10m, Estoque = 1, CategoriaId = Guid.NewGuid()
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Patch_AjustarEstoque_RetirandoMaisQueODisponivel_DeveRetornar409()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory, estoque: 3);
        using var admin = await TestData.AdminLogadoAsync(_factory);

        var response = await admin.PatchAsJsonAsync($"/api/produtos/{produtoId}/estoque", new AjustarEstoqueDto { Quantidade = -5 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(3, await TestData.EstoqueDoProdutoAsync(_factory, produtoId));
    }

    [Fact]
    public async Task Delete_Desativar_DeveEsconderProdutoDaVitrine()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory);
        using var admin = await TestData.AdminLogadoAsync(_factory);

        var delete = await admin.DeleteAsync($"/api/produtos/{produtoId}");
        var get = await admin.GetAsync($"/api/produtos/{produtoId}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}
