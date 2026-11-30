namespace MiniCommerce.Domain.Entities;

public class Carrinho
{
    private readonly List<CarrinhoItem> _itens = new();

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }

    public IReadOnlyCollection<CarrinhoItem> Itens => _itens.AsReadOnly();

    private Carrinho() { }

    public Carrinho(Guid usuarioId)
    {
        if (usuarioId == Guid.Empty)
            throw new ArgumentException("Usuário é obrigatório.", nameof(usuarioId));

        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        CriadoEm = DateTime.UtcNow;
    }

    public void AdicionarItem(Guid produtoId, int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva.", nameof(quantidade));

        var itemExistente = _itens.FirstOrDefault(i => i.ProdutoId == produtoId);

        if (itemExistente is not null)
        {
            itemExistente.AumentarQuantidade(quantidade);
        }
        else
        {
            _itens.Add(new CarrinhoItem(Id, produtoId, quantidade));
        }

        AtualizadoEm = DateTime.UtcNow;
    }

    public void AtualizarQuantidade(Guid produtoId, int novaQuantidade)
    {
        if (novaQuantidade <= 0)
        {
            RemoverItem(produtoId);
            return;
        }

        var item = _itens.FirstOrDefault(i => i.ProdutoId == produtoId)
            ?? throw new InvalidOperationException("Item não encontrado no carrinho.");

        item.AlterarQuantidade(novaQuantidade);
        AtualizadoEm = DateTime.UtcNow;
    }

    public void RemoverItem(Guid produtoId)
    {
        var item = _itens.FirstOrDefault(i => i.ProdutoId == produtoId);
        if (item is null) return;

        _itens.Remove(item);
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Limpar()
    {
        _itens.Clear();
        AtualizadoEm = DateTime.UtcNow;
    }

    public bool EstaVazio() => _itens.Count == 0;

    public int TotalItens() => _itens.Sum(i => i.Quantidade);
}