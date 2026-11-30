using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;

namespace MiniCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    /// <summary>Lista produtos ativos, com filtro por categoria, busca por nome e paginação.</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PaginaDto<ProdutoDto>>> Listar(
        [FromQuery] Guid? categoriaId,
        [FromQuery] string? busca,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10)
    {
        var resultado = await _service.ListarAsync(categoriaId, busca, pagina, tamanhoPagina);
        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProdutoDto>> ObterPorId(Guid id)
    {
        var produto = await _service.ObterPorIdAsync(id);
        if (produto is null) return NotFound();
        return Ok(produto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProdutoDto>> Criar([FromBody] CriarProdutoDto dto)
    {
        var produto = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = produto.Id }, produto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProdutoDto>> Atualizar(Guid id, [FromBody] AtualizarProdutoDto dto)
    {
        var produto = await _service.AtualizarAsync(id, dto);
        if (produto is null) return NotFound();
        return Ok(produto);
    }

    /// <summary>Ajusta o estoque: quantidade positiva repõe, negativa retira.</summary>
    [HttpPatch("{id:guid}/estoque")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProdutoDto>> AjustarEstoque(Guid id, [FromBody] AjustarEstoqueDto dto)
    {
        var produto = await _service.AjustarEstoqueAsync(id, dto);
        if (produto is null) return NotFound();
        return Ok(produto);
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
