namespace MiniCommerce.Application.DTOs;

public class PedidoDto
{
    public Guid Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public Guid UsuarioId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Desconto { get; set; }
    public decimal Total { get; set; }
    public string? CodigoCupom { get; set; }
    public IEnumerable<PedidoItemDto> Itens { get; set; } = [];
    public DateTime CriadoEm { get; set; }
    public DateTime? PagoEm { get; set; }
    public DateTime? EnviadoEm { get; set; }
    public DateTime? EntregueEm { get; set; }
    public DateTime? CanceladoEm { get; set; }
}
