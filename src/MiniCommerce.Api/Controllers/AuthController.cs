using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Application.Interfaces;

namespace MiniCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("registrar")]
    public async Task<ActionResult<TokenDto>> Registrar([FromBody] RegistrarUsuarioDto dto)
    {
        var resultado = await _service.RegistrarAsync(dto);
        return Ok(resultado);
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login([FromBody] LoginDto dto)
    {
        var resultado = await _service.LoginAsync(dto);

        if (resultado is null)
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

        return Ok(resultado);
    }
}