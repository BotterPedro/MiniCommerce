namespace MiniCommerce.Domain.Entities;

public class PedidoItem
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public string NomeProduto { get; private set; } = string.Empty;
    public decimal PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }
    public decimal Subtotal => PrecoUnitario * Quantidade;

    private PedidoItem() { }

    public PedidoItem(Guid produtoId, string nomeProduto, decimal precoUnitario, int quantidade)
    {
        if (produtoId == Guid.Empty)
            throw new ArgumentException("Produto é obrigatório.", nameof(produtoId));

        if (string.IsNullOrWhiteSpace(nomeProduto))
            throw new ArgumentException("Nome do produto é obrigatório.", nameof(nomeProduto));

        if (precoUnitario < 0)
            throw new ArgumentException("Preço não pode ser negativo.", nameof(precoUnitario));

        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva.", nameof(quantidade));

        Id = Guid.NewGuid();
        ProdutoId = produtoId;
        NomeProduto = nomeProduto.Trim();
        PrecoUnitario = precoUnitario;
        Quantidade = quantidade;
    }
}