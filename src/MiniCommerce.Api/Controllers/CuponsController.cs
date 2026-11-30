using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;

namespace MiniCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CuponsController : ControllerBase
{
    private readonly ICupomService _service;

    public CuponsController(ICupomService service)
    {
        _service = service;
    }

    /// <summary>Confere se um cupom pode ser usado em um pedido com o subtotal informado.</summary>
    [HttpGet("{codigo}/validar")]
    public async Task<ActionResult<ValidacaoCupomDto>> Validar(string codigo, [FromQuery] decimal subtotal)
    {
        var resultado = await _service.ValidarAsync(codigo, subtotal);
        return Ok(resultado);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<CupomDto>>> Listar()
    {
        var cupons = await _service.ListarAsync();
        return Ok(cupons);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CupomDto>> Criar([FromBody] CriarCupomDto dto)
    {
        var cupom = await _service.CriarAsync(dto);
        return Created($"/api/cupons/{cupom.Id}", cupom);
    }

    [HttpPatch("{id:guid}/ativar")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Ativar(Guid id)
    {
        var sucesso = await _service.AlterarStatusAsync(id, ativo: true);
        if (!sucesso) return NotFound();
        return NoContent();
    }

    [HttpPatch("{id:guid}/desativar")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Desativar(Guid id)
    {
        var sucesso = await _service.AlterarStatusAsync(id, ativo: false);
        if (!sucesso) return NotFound();
        return NoContent();
    }
}
