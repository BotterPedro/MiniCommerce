namespace MiniCommerce.Application.DTOs;

public class AdicionarItemCarrinhoDto
{
    public Guid ProdutoId { get; set; }
    public int Quantidade { get; set; } = 1;
}
