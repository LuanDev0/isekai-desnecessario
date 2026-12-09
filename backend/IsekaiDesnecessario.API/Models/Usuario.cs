using System.Text.Json.Serialization;

namespace IsekaiDesnecessario.API.Models;

public class Usuario
{
    public int Id { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;

    [JsonIgnore]
    public string SenhaHash { get; set; } = string.Empty;

    public DateTime CriadoEm    { get; set; } = DateTime.UtcNow;
    public DateTime UltimoLogin { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public ICollection<Perfil> Perfis { get; set; } = [];
}
