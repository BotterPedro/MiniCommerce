namespace MiniCommerce.Application.DTOs;

public class CupomDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal? ValorMinimoPedido { get; set; }
    public int? UsosMaximos { get; set; }
    public int UsosAtuais { get; set; }
    public DateTime? ValidadeInicio { get; set; }
    public DateTime? ValidadeFim { get; set; }
    public bool Ativo { get; set; }
    public DateTime CriadoEm { get; set; }
}
