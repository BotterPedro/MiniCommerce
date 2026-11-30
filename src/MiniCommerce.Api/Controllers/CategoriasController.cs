using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;

namespace MiniCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> Listar()
    {
        var categorias = await _service.ListarAtivasAsync();
        return Ok(categorias);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoriaDto>> ObterPorId(Guid id)
    {
        var categoria = await _service.ObterPorIdAsync(id);
        if (categoria is null) return NotFound();
        return Ok(categoria);
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoriaDto>> ObterPorSlug(string slug)
    {
        var categoria = await _service.ObterPorSlugAsync(slug);
        if (categoria is null) return NotFound();
        return Ok(categoria);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CategoriaDto>> Criar([FromBody] CriarCategoriaDto dto)
    {
        var categoria = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = categoria.Id }, categoria);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CategoriaDto>> Atualizar(Guid id, [FromBody] AtualizarCategoriaDto dto)
    {
        var categoria = await _service.AtualizarAsync(id, dto);
        if (categoria is null) return NotFound();
        return Ok(categoria);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Desativar(Guid id)
    {
        var sucesso = await _service.DesativarAsync(id);
        if (!sucesso) return NotFound();
        return NoContent();
    }
}