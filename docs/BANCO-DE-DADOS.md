# 🗄️ Banco de Dados

Banco: **SQLite**, um único arquivo em `backend/IsekaiDesnecessario.API/dados/isekai.db` (fora do git). Mapeado por EF Core (provider `Microsoft.EntityFrameworkCore.Sqlite`) em `Data/AppDbContext.cs`.

> 💾 **Backup:** copie a pasta `dados/` com o app parado. Para inspecionar o banco, qualquer visualizador SQLite serve (ex.: DB Browser for SQLite).
> 💡 SQLite guarda texto em UTF-8 — emoji em `INSERT` manual não precisa de prefixo.

---

## DbSets (tabelas)

| Propriedade (`AppDbContext`) | Tabela | Modelo |
|------------------------------|--------|--------|
| `Usuarios` | Usuarios | `Usuario` |
| `Perfis` | Perfis | `Perfil` |
| `Classes` | Classes | `Classe` |
| `BonsHabitos` | BonsHabitos | `BomHabito` |
| `MausHabitos` | MausHabitos | `MauHabito` |
| `Missoes` | Missoes | `Missao` |
| `TiposMissao` | TiposMissao | `TipoMissao` |
| `Recompensas` | Recompensas | `Recompensa` |
| `Inventario` | Inventario | `ItemInventario` |
| `HistoricoXp` | HistoricoXp | `HistoricoXp` |
| `Atributos` | Atributos | `Atributo` |
| `DiarioAcoes` | DiarioAcoes | `DiarioAcao` |
| `SnapshotsAtributo` | SnapshotsAtributo | `SnapshotAtributo` |
| `PontosAtributos` | PontosAtributos | `PontosAtributo` |
| `Experimentos` | Experimentos | `Experimento` |
| `ExperimentosDia` | ExperimentosDia | `ExperimentoDia` |

---

## Diagrama de relacionamentos

```
Usuario (usuário + senha)
  └─1:N─ Perfil  (UsuarioId nullable → null = convidado)
            │
            ├─ ClasseId ──→ Classe ──→ Atributo
            ├─1:N─ ItemInventario (snapshot de Recompensa)
            ├─1:N─ HistoricoXp
            ├─1:N─ DiarioAcao
            ├─1:N─ SnapshotAtributo ── AtributoId ─→ Atributo
            ├─N:1─ PontosAtributo (chave composta PerfilId+AtributoId) ─→ Atributo
            ├─1:N─ Experimento    ─1:N─ ExperimentoDia
            │
            │   ── Ativações (estado por-perfil; N:N com as definições) ──
            ├─1:N─ PerfilBomHabito  ──→ BomHabito   (definição)
            ├─1:N─ PerfilMauHabito  ──→ MauHabito   (definição)
            ├─1:N─ PerfilMissao     ──→ Missao      (definição)
            └─1:N─ PerfilRecompensa ──→ Recompensa  (definição)

Catálogo (definições compartilhadas; sem PerfilId):
  BomHabito / MauHabito / Missao / Recompensa
    ── AtributoId ─→ Atributo
    ── N:N ─→ Classe (vínculo multi-classe; vazio = vale p/ todas)
  Missao ── TipoId ─→ TipoMissao · MissaoPrincipalId ─→ Missao (auto-relação)

```

> **Modelo de catálogo (v0.7):** o conteúdo (hábitos/missões/recompensas) deixou de pertencer
> a um perfil. Cada item é uma **definição** do catálogo único (qualquer conta cria/edita/exclui) e cada perfil **ativa** itens via
> as tabelas `Perfil*`. O estado por-perfil (streak, conclusão, última execução, trava) vive na ativação.

### Regras de exclusão (`OnDelete`)
- **Apagar `Usuario`** → seus `Perfil` viram **convidados** (`UsuarioId = null`).
- **Apagar `Classe`/`Atributo`** → FKs viram `null` (`SetNull`) nos perfis/hábitos/missões/recompensas.
- **Apagar `Perfil`** → remove o herói e suas **ativações** (`Cascade`); as definições do catálogo permanecem.
- **Apagar uma definição** → remove em **cascata** as ativações dela em todos os perfis.

---

## Modelos

### Usuario — conta local
| Campo | Tipo | Observação |
|-------|------|-----------|
| Id | int | PK |
| NomeUsuario | string | **índice único**; gravado em minúsculas (login não diferencia maiúsculas) |
| SenhaHash | string | hash **BCrypt**. `[JsonIgnore]` — nunca sai na API |
| CriadoEm / UltimoLogin | DateTime | auditoria (UTC) |

### Perfil — o herói
| Campo | Tipo | Default | Observação |
|-------|------|---------|-----------|
| Id | int | | PK |
| UsuarioId | int? | null | null = convidado |
| Nome | string | | |
| Genero | string? | | "Masculino" / "Feminino" / "Não-binário" |
| ClasseId | int? | | FK → Classe |
| Xp | int | 0 | XP **dentro do nível atual** |
| Moedas | int | 0 | moeda de troca |
| Rank | string | "H" | calculado por `XpService` |
| Titulo | string | "Iniciante" | calculado por `XpService` |
| Nivel | int | 1 | |
| ProximoNivelXp | int | 100 | XP necessário p/ o próximo nível |
| FotoUrl | string? | | imagem em base64 (`data:image/...`) |
| XpHoje | int | 0 | XP acumulado no dia (lootbox) |
| DataXpHoje | DateTime? | | reseta `XpHoje` à meia-noite |
| UltimaLootbox | DateTime? | | controla 1×/dia |
| DesafioRecusadoEm / DesafioConcluidoEm | DateTime? | | desafio do dia |
| Principal | bool | false | perfil principal da conta (aparece no ranking) |
| PrincipalDesde | DateTime? | | data da última definição como principal |

### Classe — seed fixo (6)
| Id | Nome | Feminino | Emoji | AtributoId |
|----|------|----------|-------|------------|
| 1 | Mago | Maga | 🧙 | 1 — Inteligência |
| 2 | Bardo | Barda | 🎵 | 2 — Sabedoria |
| 3 | Guerreiro | Guerreira | ⚔️ | 3 — Físico |
| 4 | Escudeiro | Escudeira | 🛡️ | 4 — Disciplina |
| 5 | Executor | Executora | 🎯 | 5 — Foco |
| 6 | Clérigo | Clériga | ✨ | 6 — Vitalidade |

### Atributo — seed fixo (6)
| Id | Nome | Emoji | Icone | Cor | Descrição |
|----|------|-------|-------|-----|-----------|
| 1 | Inteligência | 🧠 | `inteligencia` | `#58a6ff` | Estudar, fazer cursos, resolver exercícios |
| 2 | Sabedoria | 📚 | `sabedoria` | `#bc8cff` | Ler livros, podcasts, reflexão |
| 3 | Físico | 💪 | `fisico` | `#3fb950` | Treinar, academia, exercícios físicos |
| 4 | Disciplina | ⚙️ | `disciplina` | `#f78166` | Tarefas domésticas, rotina, pontualidade |
| 5 | Foco | 🎯 | `foco` | `#ffd700` | Pomodoro, sem celular, deep work |
| 6 | Vitalidade | ❤️ | `vitalidade` | `#f85149` | Sono, hidratação, dieta, pausas |

> **Campo comum** às 4 definições (BomHabito, MauHabito, Missao, Recompensa): `TravaDias`
> (int, default 0 — dias de trava ao concluir; 0 = sem trava). Definições **não têm `PerfilId`**.

### BomHabito / MauHabito — definição (mesma estrutura)
| Campo | Tipo | Observação |
|-------|------|-----------|
| Id | int | PK |
| Habito | string | descrição |
| Xp | int | XP ganho (bom) / perdido (mau) |
| Frequencia | string | `Diário` · `Semanal` · `Mensal` · `Livre` |
| AtributoId | int? | FK → Atributo |

### Missao — definição
| Campo | Tipo | Observação |
|-------|------|-----------|
| Id | int | PK |
| Titulo | string | |
| TipoId | int | FK → TipoMissao (1=Principal, 2=Secundária, 3=Desafio) |
| RecompensaXp | int | XP ao concluir |
| RecompensaMoedas | int | moedas ao concluir |
| DataLimite | DateTime? | prazo (expira) |
| MissaoPrincipalId | int? | vincula secundária a uma principal (id de outra definição) |
| AtributoId | int? | FK → Atributo |

> `TipoMissao` tem seed fixo (`HasData`) — criado junto com o banco.

### Recompensa — definição
| Campo | Tipo | Default | Observação |
|-------|------|---------|-----------|
| Id | int | | PK |
| Nome / Descricao | string | | |
| Emoji | string | 🎁 | |
| Preco | int | | custo em moedas |
| Ativa | bool | true | vitrine ligada/desligada (criador) |
| AtributoId | int? | | requisito opcional de atributo |
| PontosNecessarios | int | 0 | pontos de atributo exigidos p/ resgatar |

### Vínculo multi-classe — join tables N:N (item ↔ `Classe`)
Tabelas implícitas (geradas pelo EF) ligando cada definição às Classes RPG às quais o item é exclusivo:
`BomHabitoClasse`, `ClasseMauHabito`, `ClasseMissao`, `ClasseRecompensa` — PK composta `(DefId, ClassesId)`, cascade nas duas pontas.
Sem linhas para um item = item **sem classe** (aparece para todos).

### Ativações — `PerfilBomHabito` / `PerfilMauHabito` / `PerfilMissao` / `PerfilRecompensa`
Estado por-perfil de cada definição ativada. Índice **único** `(PerfilId, <Def>Id)`. Cascade ao apagar perfil **ou** definição.
| Campo | Tipo | Observação |
|-------|------|-----------|
| Id | int | PK |
| PerfilId | int | FK → Perfil |
| BomHabitoId / MauHabitoId / MissaoId / RecompensaId | int | FK → definição |
| Ativo | bool | item está na lista/loja do perfil |
| Streak | int | hábitos e missões |
| UltimaExecucao | DateTime? | cooldown (hábitos) |
| Concluida / ConcluidaEm | bool / DateTime? | missões |
| TravadoAte | DateTime? | trava por timer — setado ao concluir (`hoje + TravaDias`); enquanto `> agora`, não pode desativar |

### ItemInventario — recompensa comprada (desnormalizada)
Guarda cópia de Nome/Emoji/Descricao/Preco para sobreviver à exclusão da recompensa. Campos: `RecompensaId`, `DataCompra`, `DataUso`, `Usado`.

### HistoricoXp — telemetria diária
`Data` (DateOnly), `XpHoje`, `Nivel`, `Moedas` e `XpPorHora` — array de **24 ints** serializado em JSON na coluna `XpPorHoraJson` (`[NotMapped]` no getter/setter).

### PontosAtributo — pontos persistidos por atributo
Chave composta `(PerfilId, AtributoId)`. Campo `Total` (int) acumulado a cada conclusão de hábito ou missão: `+Xp/10` (hábito) ou `+RecompensaXp/10` (missão). Usado na validação de requisitos de recompensa e na página de Status. Perfis anteriores à v0.14.0 começam com `Total = 0` (sem retroativo).

### SnapshotAtributo — foto do progresso
`AtributoId`, `Pontos`, `Data`. Usado para comparar a evolução dos atributos ao longo do tempo (página de gráficos).

### DiarioAcao — feed de conquistas
`Mensagem`, `Emoji`, `Tipo` (`nivel`, `habito_bom`, `habito_mau`, `missao`, `recompensa`, `lootbox`), `Data`. Gerado automaticamente pelos controllers a cada ação relevante.

### Experimento / ExperimentoDia — hábito em teste
`Titulo`, `Descricao`, `DuracaoDias` (default 21), `DataInicio`, `Ativo`, `Convertido`. Cada `ExperimentoDia` registra um dia marcado. Ao completar a duração, vira inativo; pode ser **convertido** em `BomHabito`.

---

## Migrations

Na v1.0 (troca do PostgreSQL pelo SQLite) o histórico recomeçou do zero. Estado atual em `Migrations/`:

| Migration | O que traz |
|-----------|-----------|
| `Inicial` | esquema completo + seed de atributos, classes e tipos de missão |

As migrations são aplicadas **automaticamente** no startup (`Database.Migrate()` no `Program.cs`) — inclusive criando o arquivo do banco na primeira execução.

Comandos (dev, com a API parada):
```bash
dotnet ef migrations add NomeDaMigration   # criar
dotnet ef database update                   # aplicar sem subir a API (opcional)
```
