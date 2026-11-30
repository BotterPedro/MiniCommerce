using System.Net;
using System.Net.Http.Json;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.IntegrationTests;

public class PedidosControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public PedidosControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private static async Task AdicionarAoCarrinhoAsync(HttpClient cliente, Guid produtoId, int quantidade)
    {
        var response = await cliente.PostAsJsonAsync("/api/carrinho/itens",
            new AdicionarItemCarrinhoDto { ProdutoId = produtoId, Quantidade = quantidade });
        response.EnsureSuccessStatusCode();
    }

    private async Task<(HttpClient Cliente, Guid ProdutoId, PedidoDto Pedido)> CriarPedidoAsync(int estoque = 10, int quantidade = 2)
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory, preco: 100m, estoque: estoque);
        var cliente = await TestData.ClienteLogadoAsync(_factory);
        await AdicionarAoCarrinhoAsync(cliente, produtoId, quantidade);

        var response = await cliente.PostAsJsonAsync("/api/pedidos", new CheckoutDto());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return (cliente, produtoId, await response.LerAsync<PedidoDto>());
    }

    [Fact]
    public async Task Post_Checkout_ComCarrinhoVazio_DeveRetornar409()
    {
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        var response = await cliente.PostAsJsonAsync("/api/pedidos", new CheckoutDto());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Post_Checkout_DeveCriarPedidoBaixarEstoqueEEsvaziarCarrinho()
    {
        var (cliente, produtoId, pedido) = await CriarPedidoAsync(estoque: 10, quantidade: 3);
        using var _ = cliente;

        Assert.Equal("Pendente", pedido.Status);
        Assert.Equal(300m, pedido.Subtotal);
        Assert.Equal(300m, pedido.Total);
        Assert.StartsWith("PED-", pedido.Numero);
        Assert.Equal(3, Assert.Single(pedido.Itens).Quantidade);

        Assert.Equal(7, await TestData.EstoqueDoProdutoAsync(_factory, produtoId));
        var carrinho = await (await cliente.GetAsync("/api/carrinho")).LerAsync<CarrinhoDto>();
        Assert.Empty(carrinho.Itens);
    }

    [Fact]
    public async Task Post_Checkout_ComCupomPercentual_DeveAplicarDesconto()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory, preco: 200m);
        var codigo = await TestData.CriarCupomAsync(_factory, TipoDescontoCupom.Percentual, 10m);
        using var cliente = await TestData.ClienteLogadoAsync(_factory);
        await AdicionarAoCarrinhoAsync(cliente, produtoId, 1);

        var response = await cliente.PostAsJsonAsync("/api/pedidos", new CheckoutDto { CodigoCupom = codigo.ToLower() });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var pedido = await response.LerAsync<PedidoDto>();
        Assert.Equal(20m, pedido.Desconto);
        Assert.Equal(180m, pedido.Total);
        Assert.Equal(codigo, pedido.CodigoCupom);
    }

    [Fact]
    public async Task Post_Checkout_ComCupomAbaixoDoValorMinimo_DeveRetornar409ESemBaixarEstoque()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory, preco: 50m, estoque: 5);
        var codigo = await TestData.CriarCupomAsync(_factory, TipoDescontoCupom.ValorFixo, 20m, valorMinimo: 100m);
        using var cliente = await TestData.ClienteLogadoAsync(_factory);
        await AdicionarAoCarrinhoAsync(cliente, produtoId, 1);

        var response = await cliente.PostAsJsonAsync("/api/pedidos", new CheckoutDto { CodigoCupom = codigo });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(5, await TestData.EstoqueDoProdutoAsync(_factory, produtoId));
    }

    [Fact]
    public async Task Post_Checkout_ComCupomEsgotado_DeveRetornar409()
    {
        var produtoId = await TestData.CriarProdutoAsync(_factory, estoque: 10);
        var codigo = await TestData.CriarCupomAsync(_factory, TipoDescontoCupom.ValorFixo, 10m, usosMaximos: 1);

        using var primeiro = await TestData.ClienteLogadoAsync(_factory);
        await AdicionarAoCarrinhoAsync(primeiro, produtoId, 1);
        var usoValido = await primeiro.PostAsJsonAsync("/api/pedidos", new CheckoutDto { CodigoCupom = codigo });

        using var segundo = await TestData.ClienteLogadoAsync(_factory);
        await AdicionarAoCarrinhoAsync(segundo, produtoId, 1);
        var usoEsgotado = await segundo.PostAsJsonAsync("/api/pedidos", new CheckoutDto { CodigoCupom = codigo });

        Assert.Equal(HttpStatusCode.Created, usoValido.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, usoEsgotado.StatusCode);
    }

    [Fact]
    public async Task Get_PedidoDeOutroCliente_DeveRetornar404()
    {
        var (dono, _, pedido) = await CriarPedidoAsync();
        dono.Dispose();
        using var outro = await TestData.ClienteLogadoAsync(_factory);

        var response = await outro.GetAsync($"/api/pedidos/{pedido.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_Meus_DeveListarApenasPedidosDoCliente()
    {
        var (cliente, _, pedido) = await CriarPedidoAsync();
        using var _c = cliente;
        await CriarPedidoAsync(); // pedido de outro cliente

        var pedidos = await (await cliente.GetAsync("/api/pedidos/meus")).LerAsync<List<PedidoDto>>();

        Assert.Equal(pedido.Id, Assert.Single(pedidos).Id);
    }

    [Fact]
    public async Task Post_Cancelar_PedidoPendente_DeveDevolverEstoque()
    {
        var (cliente, produtoId, pedido) = await CriarPedidoAsync(estoque: 10, quantidade: 4);
        using var _ = cliente;

        var response = await cliente.PostAsync($"/api/pedidos/{pedido.Id}/cancelar", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Cancelado", (await response.LerAsync<PedidoDto>()).Status);
        Assert.Equal(10, await TestData.EstoqueDoProdutoAsync(_factory, produtoId));
    }

    [Fact]
    public async Task Post_Cancelar_PedidoPagoPeloCliente_DeveRetornar409()
    {
        var (cliente, _, pedido) = await CriarPedidoAsync();
        using var _c = cliente;
        using var admin = await TestData.AdminLogadoAsync(_factory);
        await admin.PostAsync($"/api/pedidos/{pedido.Id}/pagar", null);

        var response = await cliente.PostAsync($"/api/pedidos/{pedido.Id}/cancelar", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Admin_DeveAvancarPedidoAteEntregue()
    {
        var (cliente, _, pedido) = await CriarPedidoAsync();
        cliente.Dispose();
        using var admin = await TestData.AdminLogadoAsync(_factory);

        var pago = await admin.PostAsync($"/api/pedidos/{pedido.Id}/pagar", null);
        var enviado = await admin.PostAsync($"/api/pedidos/{pedido.Id}/enviar", null);
        var entregue = await admin.PostAsync($"/api/pedidos/{pedido.Id}/entregar", null);

        Assert.Equal(HttpStatusCode.OK, pago.StatusCode);
        Assert.Equal(HttpStatusCode.OK, enviado.StatusCode);
        var final = await entregue.LerAsync<PedidoDto>();
        Assert.Equal("Entregue", final.Status);
        Assert.NotNull(final.PagoEm);
        Assert.NotNull(final.EntregueEm);
    }

    [Fact]
    public async Task Admin_EnviarPedidoNaoPago_DeveRetornar409()
    {
        var (cliente, _, pedido) = await CriarPedidoAsync();
        cliente.Dispose();
        using var admin = await TestData.AdminLogadoAsync(_factory);

        var response = await admin.PostAsync($"/api/pedidos/{pedido.Id}/enviar", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Cliente_NaoPodeMarcarPedidoComoPago()
    {
        var (cliente, _, pedido) = await CriarPedidoAsync();
        using var _c = cliente;

        var response = await cliente.PostAsync($"/api/pedidos/{pedido.Id}/pagar", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_ListarTodos_DeveFiltrarPorStatus()
    {
        var (cliente, _, pedido) = await CriarPedidoAsync();
        cliente.Dispose();
        using var admin = await TestData.AdminLogadoAsync(_factory);
        await admin.PostAsync($"/api/pedidos/{pedido.Id}/pagar", null);

        var pagos = await (await admin.GetAsync("/api/pedidos?status=Pago")).LerAsync<List<PedidoDto>>();

        Assert.Contains(pagos, p => p.Id == pedido.Id);
        Assert.All(pagos, p => Assert.Equal("Pago", p.Status));
    }
}
