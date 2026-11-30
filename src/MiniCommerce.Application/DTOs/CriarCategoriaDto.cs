namespace MiniCommerce.Application.DTOs;

public class CriarCategoriaDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Slug { get; set; }
}