using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Api.Extensions;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidosController(IPedidoService service)
    {
        _service = service;
    }

    /// <summary>Fecha o pedido com os itens do carrinho, aplicando um cupom opcional.</summary>
    [HttpPost]
    public async Task<ActionResult<PedidoDto>> Checkout([FromBody] CheckoutDto dto)
    {
        var pedido = await _service.CheckoutAsync(User.ObterUsuarioId(), dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = pedido.Id }, pedido);
    }

    [HttpGet("meus")]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> ListarMeus()
    {
        var pedidos = await _service.ListarDoUsuarioAsync(User.ObterUsuarioId());
        return Ok(pedidos);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PedidoDto>> ObterPorId(Guid id)
    {
        var pedido = await _service.ObterAsync(id, User.ObterUsuarioId(), User.IsInRole("Admin"));
        if (pedido is null) return NotFound();
        return Ok(pedido);
    }

    /// <summary>Cliente cancela pedidos pendentes; admin cancela qualquer pedido ainda não entregue. O estoque é devolvido.</summary>
    [HttpPost("{id:guid}/cancelar")]
    public async Task<ActionResult<PedidoDto>> Cancelar(Guid id)
    {
        var pedido = await _service.CancelarAsync(id, User.ObterUsuarioId(), User.IsInRole("Admin"));
        if (pedido is null) return NotFound();
        return Ok(pedido);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> ListarTodos([FromQuery] StatusPedido? status)
    {
        var pedidos = await _service.ListarTodosAsync(status);
        return Ok(pedidos);
    }

    [HttpPost("{id:guid}/pagar")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<PedidoDto>> MarcarComoPago(Guid id) => AvancarStatus(id, StatusPedido.Pago);

    [HttpPost("{id:guid}/enviar")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<PedidoDto>> MarcarComoEnviado(Guid id) => AvancarStatus(id, StatusPedido.Enviado);

    [HttpPost("{id:guid}/entregar")]
    [Authorize(Roles = "Admin")]
    public Task<ActionResult<PedidoDto>> MarcarComoEntregue(Guid id) => AvancarStatus(id, StatusPedido.Entregue);

    private async Task<ActionResult<PedidoDto>> AvancarStatus(Guid id, StatusPedido status)
    {
        var pedido = await _service.AvancarStatusAsync(id, status);
        if (pedido is null) return NotFound();
        return Ok(pedido);
    }
}
