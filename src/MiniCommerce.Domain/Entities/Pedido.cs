using MiniCommerce.Domain.Enums;

namespace MiniCommerce.Domain.Entities;

public class Pedido
{
    private readonly List<PedidoItem> _itens = new();

    public Guid Id { get; private set; }
    public string Numero { get; private set; } = string.Empty;
    public Guid UsuarioId { get; private set; }
    public StatusPedido Status { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Desconto { get; private set; }
    public decimal Total { get; private set; }
    public Guid? CupomId { get; private set; }
    public string? CodigoCupom { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? PagoEm { get; private set; }
    public DateTime? EnviadoEm { get; private set; }
    public DateTime? EntregueEm { get; private set; }
    public DateTime? CanceladoEm { get; private set; }

    public IReadOnlyCollection<PedidoItem> Itens => _itens.AsReadOnly();

    private Pedido() { }

    public Pedido(
        Guid usuarioId,
        IEnumerable<PedidoItem> itens,
        decimal subtotal,
        decimal desconto,
        Guid? cupomId = null,
        string? codigoCupom = null)
    {
        if (usuarioId == Guid.Empty)
            throw new ArgumentException("Usuário é obrigatório.", nameof(usuarioId));

        if (!itens.Any())
            throw new ArgumentException("Pedido precisa ter pelo menos um item.", nameof(itens));

        if (subtotal < 0 || desconto < 0)
            throw new ArgumentException("Valores não podem ser negativos.");

        if (desconto > subtotal)
            throw new ArgumentException("Desconto não pode ser maior que o subtotal.");

        Id = Guid.NewGuid();
        Numero = GerarNumero();
        UsuarioId = usuarioId;
        Status = StatusPedido.Pendente;
        Subtotal = subtotal;
        Desconto = desconto;
        Total = subtotal - desconto;
        CupomId = cupomId;
        CodigoCupom = codigoCupom;
        CriadoEm = DateTime.UtcNow;

        _itens.AddRange(itens);
    }

    public void MarcarComoPago()
    {
        if (Status != StatusPedido.Pendente)
            throw new InvalidOperationException($"Não é possível pagar um pedido com status '{Status}'.");

        Status = StatusPedido.Pago;
        PagoEm = DateTime.UtcNow;
    }

    public void MarcarComoEnviado()
    {
        if (Status != StatusPedido.Pago)
            throw new InvalidOperationException($"Não é possível enviar um pedido com status '{Status}'.");

        Status = StatusPedido.Enviado;
        EnviadoEm = DateTime.UtcNow;
    }

    public void MarcarComoEntregue()
    {
        if (Status != StatusPedido.Enviado)
            throw new InvalidOperationException($"Não é possível entregar um pedido com status '{Status}'.");

        Status = StatusPedido.Entregue;
        EntregueEm = DateTime.UtcNow;
    }

    public void Cancelar()
    {
        if (Status == StatusPedido.Entregue)
            throw new InvalidOperationException("Pedidos entregues não podem ser cancelados.");

        if (Status == StatusPedido.Cancelado)
            return;

        Status = StatusPedido.Cancelado;
        CanceladoEm = DateTime.UtcNow;
    }

    private static string GerarNumero()
    {
        var agora = DateTime.UtcNow;
        return $"PED-{agora:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";
    }
}