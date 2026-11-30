using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Api.Extensions;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;

namespace MiniCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CarrinhoController : ControllerBase
{
    private readonly ICarrinhoService _service;

    public CarrinhoController(ICarrinhoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<CarrinhoDto>> Obter()
    {
        var carrinho = await _service.ObterAsync(User.ObterUsuarioId());
        return Ok(carrinho);
    }

    [HttpPost("itens")]
    public async Task<ActionResult<CarrinhoDto>> AdicionarItem([FromBody] AdicionarItemCarrinhoDto dto)
    {
        var carrinho = await _service.AdicionarItemAsync(User.ObterUsuarioId(), dto);
        return Ok(carrinho);
    }

    /// <summary>Define a quantidade de um item. Quantidade zero remove o item.</summary>
    [HttpPut("itens/{produtoId:guid}")]
    public async Task<ActionResult<CarrinhoDto>> AtualizarItem(Guid produtoId, [FromBody] AtualizarItemCarrinhoDto dto)
    {
        var carrinho = await _service.AtualizarItemAsync(User.ObterUsuarioId(), produtoId, dto);
        return Ok(carrinho);
    }

    [HttpDelete("itens/{produtoId:guid}")]
    public async Task<ActionResult<CarrinhoDto>> RemoverItem(Guid produtoId)
    {
        var carrinho = await _service.RemoverItemAsync(User.ObterUsuarioId(), produtoId);
        return Ok(carrinho);
    }

    [HttpDelete]
    public async Task<IActionResult> Limpar()
    {
        await _service.LimparAsync(User.ObterUsuarioId());
        return NoContent();
    }
}
