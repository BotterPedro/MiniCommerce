namespace MiniCommerce.Application.DTOs;

/// <summary>
/// Quantidade positiva adiciona ao estoque; negativa remove.
/// </summary>
public class AjustarEstoqueDto
{
    public int Quantidade { get; set; }
}
