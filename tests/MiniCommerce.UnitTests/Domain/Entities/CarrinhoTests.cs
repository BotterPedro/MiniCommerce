using MiniCommerce.Domain.Entities;

namespace MiniCommerce.UnitTests.Domain.Entities;

public class CarrinhoTests
{
    private static readonly Guid ProdutoA = Guid.NewGuid();
    private static readonly Guid ProdutoB = Guid.NewGuid();

    [Fact]
    public void Construtor_SemUsuario_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Carrinho(Guid.Empty));
    }

    [Fact]
    public void AdicionarItem_ProdutoRepetido_DeveSomarQuantidade()
    {
        var carrinho = new Carrinho(Guid.NewGuid());

        carrinho.AdicionarItem(ProdutoA, 2);
        carrinho.AdicionarItem(ProdutoA, 3);

        var item = Assert.Single(carrinho.Itens);
        Assert.Equal(5, item.Quantidade);
    }

    [Fact]
    public void AdicionarItem_QuantidadeZero_DeveLancarExcecao()
    {
        var carrinho = new Carrinho(Guid.NewGuid());

        Assert.Throws<ArgumentException>(() => carrinho.AdicionarItem(ProdutoA, 0));
    }

    [Fact]
    public void AtualizarQuantidade_ParaZero_DeveRemoverItem()
    {
        var carrinho = new Carrinho(Guid.NewGuid());
        carrinho.AdicionarItem(ProdutoA, 2);

        carrinho.AtualizarQuantidade(ProdutoA, 0);

        Assert.True(carrinho.EstaVazio());
    }

    [Fact]
    public void AtualizarQuantidade_ItemInexistente_DeveLancarExcecao()
    {
        var carrinho = new Carrinho(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => carrinho.AtualizarQuantidade(ProdutoA, 1));
    }

    [Fact]
    public void TotalItens_DeveSomarQuantidadesDeTodosOsItens()
    {
        var carrinho = new Carrinho(Guid.NewGuid());
        carrinho.AdicionarItem(ProdutoA, 2);
        carrinho.AdicionarItem(ProdutoB, 3);

        Assert.Equal(5, carrinho.TotalItens());
    }

    [Fact]
    public void Limpar_DeveRemoverTodosOsItens()
    {
        var carrinho = new Carrinho(Guid.NewGuid());
        carrinho.AdicionarItem(ProdutoA, 1);
        carrinho.AdicionarItem(ProdutoB, 1);

        carrinho.Limpar();

        Assert.True(carrinho.EstaVazio());
    }
}
