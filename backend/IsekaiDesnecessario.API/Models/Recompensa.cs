using System.Text.Json.Serialization;

namespace IsekaiDesnecessario.API.Models;

// Definição (molde) de uma recompensa.
// A ativação no perfil (estar na loja do perfil) vive em PerfilRecompensa.
public class Recompensa
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Emoji { get; set; } = "🎁";
    public int Preco { get; set; }
    public bool Ativa { get; set; } = true;

    // Requisito de atributo para resgatar (opcional)
    public int? AtributoId { get; set; }
    [JsonIgnore] public Atributo? Atributo { get; set; }
    public int PontosNecessarios { get; set; } = 0;

    // Trava por timer (dias): ao resgatar, a ativação fica travada por N dias e não
    // pode ser desativada. 0 = sem trava. Definido pelo criador do item.
    public int TravaDias { get; set; }

    // Classes RPG às quais o item é exclusivo (vazio = vale para todas).
    [JsonIgnore] public ICollection<Classe> Classes { get; set; } = [];

    [JsonIgnore] public ICollection<PerfilRecompensa> Ativacoes { get; set; } = [];
}
