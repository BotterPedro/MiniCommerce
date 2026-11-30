using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Api.Extensions;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;

namespace MiniCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }
    [HttpGet("me")]
    public async Task<ActionResult<UsuarioDto>> ObterMeuPerfil()
    {
        var usuarioId = User.ObterUsuarioId();
        var usuario = await _service.ObterPorIdAsync(usuarioId);

        if (usuario is null) return NotFound();
        return Ok(usuario);
    }
    [HttpPut("me")]
    public async Task<ActionResult<UsuarioDto>> AtualizarMeuPerfil([FromBody] AtualizarUsuarioDto dto)
    {
        var usuarioId = User.ObterUsuarioId();
        var usuario = await _service.AtualizarAsync(usuarioId, dto);
        return Ok(usuario);
    }
    [HttpPut("me/senha")]
    public async Task<IActionResult> AlterarMinhaSenha([FromBody] AlterarSenhaDto dto)
    {
        var usuarioId = User.ObterUsuarioId();
        await _service.AlterarSenhaAsync(usuarioId, dto);
        return NoContent();
    }
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<UsuarioDto>>> Listar()
    {
        var usuarios = await _service.ListarAsync();
        return Ok(usuarios);
    }
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UsuarioDto>> ObterPorId(Guid id)
    {
        var usuario = await _service.ObterPorIdAsync(id);
        if (usuario is null) return NotFound();
        return Ok(usuario);
    }
    [HttpPut("{id:guid}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UsuarioDto>> AlterarRole(Guid id, [FromBody] AlterarRoleDto dto)
    {
        var adminId = User.ObterUsuarioId();
        var usuario = await _service.AlterarRoleAsync(id, adminId, dto);

        if (usuario is null) return NotFound();
        return Ok(usuario);
    }
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var adminId = User.ObterUsuarioId();
        var deletou = await _service.DeletarAsync(id, adminId);

        if (!deletou) return NotFound();
        return NoContent();
    }
}