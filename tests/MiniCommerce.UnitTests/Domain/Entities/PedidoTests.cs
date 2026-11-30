using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.UnitTests.Domain.Entities;

public class PedidoTests
{
    private static Pedido NovoPedido(decimal subtotal = 100m, decimal desconto = 0m) =>
        new(Guid.NewGuid(),
            [new PedidoItem(Guid.NewGuid(), "Produto", subtotal, 1)],
            subtotal,
            desconto);

    [Fact]
    public void Construtor_DeveCalcularTotalEComecarPendente()
    {
        var pedido = NovoPedido(subtotal: 200m, desconto: 30m);

        Assert.Equal(170m, pedido.Total);
        Assert.Equal(StatusPedido.Pendente, pedido.Status);
        Assert.StartsWith("PED-", pedido.Numero);
    }

    [Fact]
    public void Construtor_SemItens_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Pedido(Guid.NewGuid(), [], 0m, 0m));
    }

    [Fact]
    public void Construtor_DescontoMaiorQueSubtotal_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => NovoPedido(subtotal: 50m, desconto: 60m));
    }

    [Fact]
    public void FluxoCompleto_DevePassarPorTodosOsStatusEmOrdem()
    {
        var pedido = NovoPedido();

        pedido.MarcarComoPago();
        pedido.MarcarComoEnviado();
        pedido.MarcarComoEntregue();

        Assert.Equal(StatusPedido.Entregue, pedido.Status);
        Assert.NotNull(pedido.PagoEm);
        Assert.NotNull(pedido.EnviadoEm);
        Assert.NotNull(pedido.EntregueEm);
    }

    [Fact]
    public void MarcarComoEnviado_SemPagamento_DeveLancarExcecao()
    {
        var pedido = NovoPedido();

        Assert.Throws<InvalidOperationException>(() => pedido.MarcarComoEnviado());
    }

    [Fact]
    public void Cancelar_PedidoEntregue_DeveLancarExcecao()
    {
        var pedido = NovoPedido();
        pedido.MarcarComoPago();
        pedido.MarcarComoEnviado();
        pedido.MarcarComoEntregue();

        Assert.Throws<InvalidOperationException>(() => pedido.Cancelar());
    }

    [Fact]
    public void Cancelar_PedidoPendente_DeveRegistrarCancelamento()
    {
        var pedido = NovoPedido();

        pedido.Cancelar();

        Assert.Equal(StatusPedido.Cancelado, pedido.Status);
        Assert.NotNull(pedido.CanceladoEm);
    }

    [Fact]
    public void PedidoItem_SubtotalDeveSerPrecoVezesQuantidade()
    {
        var item = new PedidoItem(Guid.NewGuid(), "Produto", 25.50m, 4);

        Assert.Equal(102m, item.Subtotal);
    }
}
