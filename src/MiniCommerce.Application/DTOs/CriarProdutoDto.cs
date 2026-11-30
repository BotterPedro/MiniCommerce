namespace MiniCommerce.Application.DTOs;

public class CriarProdutoDto
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public Guid CategoriaId { get; set; }
    public string? ImagemUrl { get; set; }
}
