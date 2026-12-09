using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using IsekaiDesnecessario.API;
using IsekaiDesnecessario.API.Data;
using IsekaiDesnecessario.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Pasta com tudo que é do usuário: banco SQLite e chave de sessão. Backup = copiar essa pasta.
var pastaDados = Path.GetFullPath(builder.Configuration["Dados:Pasta"] ?? "dados", builder.Environment.ContentRootPath);
Directory.CreateDirectory(pastaDados);
var chaveJwt = new ChaveJwt(pastaDados);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={Path.Combine(pastaDados, "isekai.db")}"));
builder.Services.AddSingleton(chaveJwt);
builder.Services.AddScoped<XpService>();
builder.Services.AddScoped<LootboxService>();
builder.Services.AddScoped<MissaoService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PontosAtributoService>();
builder.Services.AddHostedService<DiarioLimpezaService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.MapInboundClaims = false; // preserva "sub" sem remap para NameIdentifier
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = AuthService.Issuer,
            ValidAudience            = AuthService.Audience,
            IssuerSigningKey         = chaveJwt.Chave,
        };
    });
builder.Services.AddAuthorization();

// Só usado no modo desenvolvimento (Angular em :4200 chamando a API em :5008).
builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

builder.Services.Configure<FormOptions>(opt => opt.MultipartBodyLengthLimit = Limites.TamanhoMaxFotoBytes);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

// Modo uso diário: serve o Angular compilado (npm run build) na mesma porta da API.
var pastaFront = Path.GetFullPath(
    builder.Configuration["Frontend:Pasta"] ?? "../../frontend/isekai-desnecessario-app/dist/isekai-desnecessario/browser",
    builder.Environment.ContentRootPath);
var frontCompilado = File.Exists(Path.Combine(pastaFront, "index.html"));
PhysicalFileProvider? arquivosFront = frontCompilado ? new PhysicalFileProvider(pastaFront) : null;
if (arquivosFront is not null)
{
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = arquivosFront });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = arquivosFront });
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok("healthy"));
if (arquivosFront is not null)
    app.MapFallbackToFile("index.html", new StaticFileOptions { FileProvider = arquivosFront });
else
    app.Logger.LogWarning("Frontend compilado não encontrado em {Pasta} — rode 'npm run build' ou use 'npm start' (porta 4200).", pastaFront);

app.Run();
