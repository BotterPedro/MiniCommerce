namespace MiniCommerce.Application.DTOs;

public class CarrinhoDto
{
    public IEnumerable<CarrinhoItemDto> Itens { get; set; } = [];
    public int TotalItens { get; set; }
    public decimal Subtotal { get; set; }
}
