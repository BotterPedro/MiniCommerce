namespace MiniCommerce.Application.DTOs;

public class CategoriaDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool Ativa { get; set; }
    public DateTime CriadaEm { get; set; }
}