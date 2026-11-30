namespace MiniCommerce.Domain.Entities;

public class CarrinhoItem
{
    public Guid Id { get; private set; }
    public Guid CarrinhoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public int Quantidade { get; private set; }
    public DateTime AdicionadoEm { get; private set; }

    private CarrinhoItem() { }

    internal CarrinhoItem(Guid carrinhoId, Guid produtoId, int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva.", nameof(quantidade));

        Id = Guid.NewGuid();
        CarrinhoId = carrinhoId;
        ProdutoId = produtoId;
        Quantidade = quantidade;
        AdicionadoEm = DateTime.UtcNow;
    }

    internal void AumentarQuantidade(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva.", nameof(quantidade));

        Quantidade += quantidade;
    }

    internal void AlterarQuantidade(int novaQuantidade)
    {
        if (novaQuantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva.", nameof(novaQuantidade));

        Quantidade = novaQuantidade;
    }
}