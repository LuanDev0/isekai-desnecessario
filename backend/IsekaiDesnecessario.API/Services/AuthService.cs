using IsekaiDesnecessario.API.Data;
using IsekaiDesnecessario.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace IsekaiDesnecessario.API.Services;

public class AuthService(AppDbContext db, ChaveJwt chave, ILogger<AuthService> logger)
{
    public const string Issuer   = "isekai-api";
    public const string Audience = "isekai-app";

    private static readonly TimeSpan SessaoCurta  = TimeSpan.FromHours(12);
    private static readonly TimeSpan SessaoLonga  = TimeSpan.FromDays(30);

    public async Task<(string jwt, Usuario usuario, List<Perfil> perfis)> RegistrarAsync(string nomeUsuario, string senha, bool manterConectado)
    {
        var nome = NormalizarNome(nomeUsuario);
        if (nome.Length < 3)
            throw new ArgumentException("O nome de usuário deve ter pelo menos 3 caracteres.");
        if (senha.Length < 4)
            throw new ArgumentException("A senha deve ter pelo menos 4 caracteres.");
        if (await db.Usuarios.AnyAsync(u => u.NomeUsuario == nome))
            throw new InvalidOperationException("Nome de usuário já existe.");

        var usuario = new Usuario
        {
            NomeUsuario = nome,
            SenhaHash   = BCrypt.Net.BCrypt.HashPassword(senha, workFactor: 11),
        };
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        logger.LogInformation("Novo usuário registrado: {UsuarioId} ({Nome})", usuario.Id, nome);
        return (GerarJwt(usuario, manterConectado), usuario, []);
    }

    public async Task<(string jwt, Usuario usuario, List<Perfil> perfis)> LoginAsync(string nomeUsuario, string senha, bool manterConectado)
    {
        var nome = NormalizarNome(nomeUsuario);
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.NomeUsuario == nome);

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(senha, usuario.SenhaHash))
        {
            logger.LogWarning("Tentativa de login falhou para {Nome}", nome);
            throw new UnauthorizedAccessException("Usuário ou senha incorretos.");
        }

        usuario.UltimoLogin = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var perfis = await db.Perfis.Where(p => p.UsuarioId == usuario.Id).ToListAsync();
        return (GerarJwt(usuario, manterConectado), usuario, perfis);
    }

    private static string NormalizarNome(string nome) => nome.Trim().ToLowerInvariant();

    private string GerarJwt(Usuario usuario, bool manterConectado)
    {
        var creds  = new SigningCredentials(chave.Chave, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim("nome", usuario.NomeUsuario),
        };

        var token = new JwtSecurityToken(
            issuer:             Issuer,
            audience:           Audience,
            claims:             claims,
            expires:            DateTime.UtcNow.Add(manterConectado ? SessaoLonga : SessaoCurta),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// Chave de assinatura gerada no primeiro uso e guardada na pasta de dados —
// cada instalação tem a sua, sem segredo versionado no repositório.
public class ChaveJwt
{
    public SymmetricSecurityKey Chave { get; }

    public ChaveJwt(string pastaDados)
    {
        var arquivo = Path.Combine(pastaDados, "jwt.key");
        if (!File.Exists(arquivo))
            File.WriteAllBytes(arquivo, System.Security.Cryptography.RandomNumberGenerator.GetBytes(64));
        Chave = new SymmetricSecurityKey(File.ReadAllBytes(arquivo));
    }
}
