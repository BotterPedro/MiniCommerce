using MiniCommerce.Domain.Entities;

namespace MiniCommerce.UnitTests.Domain.Entities;

public class ProdutoTests
{
    private static readonly Guid CategoriaId = Guid.NewGuid();

    [Fact]
    public void Construtor_ComDadosValidos_DeveCriarProduto()
    {
        var produto = new Produto("Notebook", "Dell XPS 15", 8999.90m, 10, CategoriaId);

        Assert.NotEqual(Guid.Empty, produto.Id);
        Assert.Equal("Notebook", produto.Nome);
        Assert.Equal(8999.90m, produto.Preco);
        Assert.Equal(10, produto.Estoque);
        Assert.True(produto.Ativa);
    }

    [Fact]
    public void Construtor_DeveArredondarPrecoPara2Casas()
    {
        var produto = new Produto("Teste", "Desc", 99.999m, 10, CategoriaId);

        Assert.Equal(100.00m, produto.Preco);
    }

    [Fact]
    public void Construtor_ComPrecoNegativo_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() =>
            new Produto("Teste", "Desc", -1m, 10, CategoriaId));
    }

    [Fact]
    public void Construtor_ComEstoqueNegativo_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() =>
            new Produto("Teste", "Desc", 10m, -1, CategoriaId));
    }

    [Fact]
    public void Construtor_ComCategoriaVazia_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() =>
            new Produto("Teste", "Desc", 10m, 10, Guid.Empty));
    }

    [Fact]
    public void ReduzirEstoque_ComEstoqueSuficiente_DeveReduzir()
    {
        var produto = new Produto("Teste", "Desc", 10m, 10, CategoriaId);
        produto.ReduzirEstoque(3);

        Assert.Equal(7, produto.Estoque);
    }

    [Fact]
    public void ReduzirEstoque_ComEstoqueInsuficiente_DeveLancarExcecao()
    {
        var produto = new Produto("Teste", "Desc", 10m, 5, CategoriaId);

        Assert.Throws<InvalidOperationException>(() => produto.ReduzirEstoque(10));
    }

    [Fact]
    public void AumentarEstoque_DeveIncrementar()
    {
        var produto = new Produto("Teste", "Desc", 10m, 5, CategoriaId);
        produto.AumentarEstoque(3);

        Assert.Equal(8, produto.Estoque);
    }

    [Fact]
    public void TemEstoquePara_DeveRetornarCorreto()
    {
        var produto = new Produto("Teste", "Desc", 10m, 5, CategoriaId);

        Assert.True(produto.TemEstoquePara(5));
        Assert.False(produto.TemEstoquePara(6));
    }

    [Fact]
    public void Desativar_DeveMarcarComoInativa()
    {
        var produto = new Produto("Teste", "Desc", 10m, 10, CategoriaId);
        produto.Desativar();

        Assert.False(produto.Ativa);
    }
}