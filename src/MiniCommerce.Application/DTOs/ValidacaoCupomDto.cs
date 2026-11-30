namespace MiniCommerce.Application.DTOs;

public class ValidacaoCupomDto
{
    public string Codigo { get; set; } = string.Empty;
    public bool Valido { get; set; }
    public decimal Desconto { get; set; }
    public string? Mensagem { get; set; }
}
