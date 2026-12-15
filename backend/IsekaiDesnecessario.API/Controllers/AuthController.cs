using Microsoft.AspNetCore.Mvc;
using IsekaiDesnecessario.API.Services;

namespace IsekaiDesnecessario.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] LoginDto dto)
    {
        try
        {
            var (jwt, usuario, perfis) = await authService.RegistrarAsync(dto.NomeUsuario, dto.Senha, dto.ManterConectado);
            return Ok(new { token = jwt, usuario, perfis });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        try
        {
            var (jwt, usuario, perfis) = await authService.LoginAsync(dto.NomeUsuario, dto.Senha, dto.ManterConectado);
            return Ok(new { token = jwt, usuario, perfis });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { erro = ex.Message });
        }
    }
}

public record LoginDto(string NomeUsuario, string Senha, bool ManterConectado);
