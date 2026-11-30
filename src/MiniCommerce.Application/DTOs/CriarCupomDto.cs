using MiniCommerce.Domain.Enums;

namespace MiniCommerce.Application.DTOs;

public class CriarCupomDto
{
    public string Codigo { get; set; } = string.Empty;
    public TipoDescontoCupom Tipo { get; set; }
    public decimal Valor { get; set; }
    public decimal? ValorMinimoPedido { get; set; }
    public int? UsosMaximos { get; set; }
    public DateTime? ValidadeInicio { get; set; }
    public DateTime? ValidadeFim { get; set; }
}
