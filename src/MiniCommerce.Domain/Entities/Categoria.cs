namespace MiniCommerce.Domain.Entities;

public class Categoria
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public bool Ativa { get; private set; }
    public DateTime CriadaEm { get; private set; }

    private Categoria() { }

    public Categoria(string nome, string? slug = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Slug = string.IsNullOrWhiteSpace(slug) ? GerarSlug(nome) : slug.Trim().ToLowerInvariant();
        Ativa = true;
        CriadaEm = DateTime.UtcNow;
    }

    public void Atualizar(string nome, string? slug = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));

        Nome = nome.Trim();

        if (!string.IsNullOrWhiteSpace(slug))
            Slug = slug.Trim().ToLowerInvariant();
    }

    public void Ativar() => Ativa = true;
    public void Desativar() => Ativa = false;

    private static string GerarSlug(string nome)
    {
        var slug = nome.Trim().ToLowerInvariant();

        var mapa = new Dictionary<char, char>
        {
            ['á'] = 'a', ['à'] = 'a', ['ã'] = 'a', ['â'] = 'a',
            ['é'] = 'e', ['ê'] = 'e',
            ['í'] = 'i',
            ['ó'] = 'o', ['ô'] = 'o', ['õ'] = 'o',
            ['ú'] = 'u',
            ['ç'] = 'c'
        };

        var resultado = new System.Text.StringBuilder();

        foreach (var c in slug)
        {
            if (mapa.TryGetValue(c, out var substituido))
                resultado.Append(substituido);
            else if (char.IsLetterOrDigit(c))
                resultado.Append(c);
            else if (c == ' ')
                resultado.Append('-');
        }

        return resultado.ToString();
    }
}