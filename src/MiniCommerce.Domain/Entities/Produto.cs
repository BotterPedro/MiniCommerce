namespace MiniCommerce.Domain.Entities;

public class Produto
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public decimal Preco { get; private set; }
    public int Estoque { get; private set; }
    public string? ImagemUrl { get; private set; }
    public bool Ativa { get; private set; }
    public Guid CategoriaId { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }

    private Produto() { }

    public Produto(string nome, string descricao, decimal preco, int estoque, Guid categoriaId, string? imagemUrl = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));

        if (preco < 0)
            throw new ArgumentException("Preço não pode ser negativo.", nameof(preco));

        if (estoque < 0)
            throw new ArgumentException("Estoque não pode ser negativo.", nameof(estoque));

        if (categoriaId == Guid.Empty)
            throw new ArgumentException("Categoria é obrigatória.", nameof(categoriaId));

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Descricao = descricao?.Trim() ?? string.Empty;
        Preco = Math.Round(preco, 2);
        Estoque = estoque;
        CategoriaId = categoriaId;
        ImagemUrl = imagemUrl;
        Ativa = true;
        CriadoEm = DateTime.UtcNow;
    }

    public void Atualizar(string nome, string descricao, decimal preco, Guid categoriaId, string? imagemUrl)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));

        if (preco < 0)
            throw new ArgumentException("Preço não pode ser negativo.", nameof(preco));

        if (categoriaId == Guid.Empty)
            throw new ArgumentException("Categoria é obrigatória.", nameof(categoriaId));

        Nome = nome.Trim();
        Descricao = descricao?.Trim() ?? string.Empty;
        Preco = Math.Round(preco, 2);
        CategoriaId = categoriaId;
        ImagemUrl = imagemUrl;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Ativar() => Ativa = true;
    public void Desativar() => Ativa = false;

    public void AumentarEstoque(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva.", nameof(quantidade));

        Estoque += quantidade;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void ReduzirEstoque(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva.", nameof(quantidade));

        if (quantidade > Estoque)
            throw new InvalidOperationException($"Estoque insuficiente para '{Nome}'. Disponível: {Estoque}, solicitado: {quantidade}.");

        Estoque -= quantidade;
        AtualizadoEm = DateTime.UtcNow;
    }

    public bool TemEstoquePara(int quantidade) => Estoque >= quantidade;
}