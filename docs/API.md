# 🔌 API REST

Base: **`http://localhost:5008/api`** (ou `/api` relativo, no front compilado) · Swagger UI: `http://localhost:5008/swagger`

A maioria das rotas escopa pelo perfil via query string `?perfilId=X` e **exige JWT** (`Authorization: Bearer <token>`) — ver [Autenticação](#autenticação--apiauth).

---

## Autenticação — `/api/auth`

Rotas **públicas** (sem token). Todas devolvem `{ token, usuario, perfis }`.

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/auth/registrar` | Cria conta `{ nomeUsuario, senha, manterConectado }` — usuário ≥ 3 caracteres (único, sem diferenciar maiúsculas), senha ≥ 4; guardada com **BCrypt**. `409` se o usuário já existe |
| POST | `/auth/login` | Login `{ nomeUsuario, senha, manterConectado }`. `401` se usuário/senha não conferem |

O objeto `usuario` é `{ id, nomeUsuario }`.

O JWT leva o `UsuarioId` no claim `sub` e expira em **30 dias** com `manterConectado: true` ou **12 horas** sem. É assinado com a chave local `dados/jwt.key` (gerada no primeiro uso). O frontend o injeta via interceptor em todas as chamadas.

---

## Perfil — `/api/perfil`  *(exige token)*

Escopado pela conta do token. `GarantirDonoDoPerfilAsync` impede acesso a perfil de outro usuário (anti-IDOR).

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/perfil/{id}` | Busca um perfil (valida que pertence ao usuário logado) |
| GET | `/perfil/ranking?top=N` | Top-N perfis ordenados por Nível → XP — **só perfis `Principal=true`** (padrão: 50, máx: 100) |
| GET | `/perfil/ranking/atributos?atributoId=X&top=N` | Top-N por pontos de atributo — `atributoId` omitido = ranking total (soma de todos); com `atributoId` = ranking do atributo específico (exclui quem tem 0 pts) |
| GET | `/perfil/meus` | Lista os perfis **da conta autenticada** (migra automaticamente o mais antigo como principal se nenhum tiver `Principal=true`) |
| GET | `/perfil/orfaos` | Lista perfis **sem dono** (convidados), para reivindicar após login |
| POST | `/perfil` | Cria perfil na conta logada (limite de **3 por conta**; primeiro perfil já nasce como `Principal=true`) |
| POST | `/perfil/{id}/vincular` | Reivindica um perfil órfão para a conta logada |
| POST | `/perfil/{id}/desvincular` | Remove o vínculo (perfil volta a convidado; **não** é excluído) |
| PATCH | `/perfil/{id}/info` | Atualiza só **nome, classe e gênero** (`{ nome, classeId, genero }`) |
| DELETE | `/perfil/{id}` | Exclui o perfil |
| POST | `/perfil/{id}/xp?quantidade=N` | Adiciona XP manualmente |
| POST | `/perfil/{id}/reset` | Zera XP/moedas/nível e **remove as ativações** de hábitos/missões do perfil (definições do catálogo permanecem) |
| POST | `/perfil/{id}/foto` | Upload de foto (`multipart`, campo `arquivo`; ≤5MB; jpg/jpeg/jfif/png/webp/gif) |
| POST | `/perfil/{id}/definir-principal` | Define este perfil como o principal da conta (cooldown: só no **dia 1** de cada mês) |
| POST | `/perfil/{id}/desafio/recusar` | Marca o desafio do dia como recusado |
| POST | `/perfil/{id}/desafio/concluir` | Marca o desafio do dia como concluído |
| GET | `/perfil/{id}/lootbox/status` | `{ disponivel, xpHoje, xpNecessario:1000, jaAbriuHoje }` |
| POST | `/perfil/{id}/lootbox/abrir` | Abre a lootbox (precisa 1000 XP no dia, 1×/dia) → `{ recompensa, chance }` |

> O frontend também chama `/perfil/{id}/historico` e `/perfil/{id}/historico/upsert` (controller `HistoricoController`).

---

## Classes — `/api/classes`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/classes` | Lista as 6 classes com atributo aninhado (inclui `nomeFeminino`) |

---

## Hábitos — `/api/habitos`

> **Modelo de catálogo:** `GET .../bons` e `.../maus` retornam os hábitos **ativos no perfil**
> (definição achatada + estado da ativação). `POST` **cria uma definição** no catálogo único e já a
> ativa no perfil. `PUT`/`DELETE` atuam na **definição** (qualquer conta pode). As ações
> (`completar`/`registrar`) operam na **ativação** do perfil.
>
> **Multi-classe:** `POST` aceita `classeIds[]` (vínculo a Classes RPG; vazio = vale para todas). O `catalogo`
> devolve `classeIds` + `bloqueado` (item exclusivo de classe que o perfil não tem → vem bloqueado, sem sumir).
> `ativar` recusa (`400`) item exclusivo de outra classe. O `PUT` **não** edita os vínculos de classe.
> Vale para missões e recompensas também.
>
> **Trava:** `POST` aceita `travaDias` (int). Ao concluir um item com `travaDias>0`, a ativação trava
> por N dias e `desativar` recusa (`400`) até a trava expirar.

### Bons
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/habitos/bons?perfilId=X` | Hábitos **ativos** no perfil |
| GET | `/habitos/bons/catalogo?perfilId=X` | Catálogo completo + flags `ativo`/`bloqueado` + `classeIds` |
| POST | `/habitos/bons` | Cria definição + ativa no perfil |
| PUT | `/habitos/bons/{id}` | Edita a definição (Habito, Xp, Frequencia, AtributoId) |
| DELETE | `/habitos/bons/{id}` | Exclui a definição (ativações caem em cascata) |
| POST | `/habitos/bons/{id}/ativar?perfilId=X` | Ativa a definição no perfil |
| POST | `/habitos/bons/{id}/desativar?perfilId=X` | Desativa do perfil |
| POST | `/habitos/bons/{id}/completar?perfilId=X` | Completa → **+XP**, +streak, diário (respeita cooldown) |

### Maus
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/habitos/maus?perfilId=X` | Maus hábitos **ativos** no perfil |
| GET | `/habitos/maus/catalogo?perfilId=X` | Catálogo disponível + flag `ativo` |
| POST | `/habitos/maus` | Cria definição + ativa no perfil |
| PUT | `/habitos/maus/{id}` | Edita a definição |
| DELETE | `/habitos/maus/{id}` | Exclui a definição |
| POST | `/habitos/maus/{id}/ativar?perfilId=X` | Ativa no perfil |
| POST | `/habitos/maus/{id}/desativar?perfilId=X` | Desativa do perfil |
| POST | `/habitos/maus/{id}/registrar?perfilId=X` | Registra → **−XP** (pode regredir nível) |

**Cooldown por frequência:** `Diário` (1×/dia) · `Semanal` (1×/semana, semana começa no domingo) · `Mensal` (1×/mês) · `Livre` (sem cooldown, sempre disponível).

---

## Missões — `/api/missoes`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/missoes?perfilId=X` | Missões **ativas** no perfil (com `Tipo`, ordenadas por TipoId) |
| GET | `/missoes/tipos` | Lista os tipos de missão |
| GET | `/missoes/catalogo?perfilId=X` | Catálogo completo + flags `ativo`/`bloqueado` + `classeIds` |
| POST | `/missoes` | Cria definição + ativa no perfil |
| PUT | `/missoes/{id}` | Edita a definição |
| DELETE | `/missoes/{id}` | Exclui a definição (ativações em cascata) |
| POST | `/missoes/{id}/ativar?perfilId=X` | Ativa no perfil; se for missão principal, ativa automaticamente as secundárias vinculadas |
| POST | `/missoes/{id}/desativar?perfilId=X` | Desativa do perfil; se for missão principal, desativa automaticamente as secundárias vinculadas |
| POST | `/missoes/{id}/completar?perfilId=X` | Conclui → **+XP +moedas**; auto-conclui secundárias vinculadas (`MissaoPrincipalId`) |
| POST | `/missoes/{id}/resetar?perfilId=X` | Marca a ativação como não concluída |
| GET | `/missoes/jornada?perfilId=X` | Agrega missões concluídas das **últimas 12 semanas** (semana = segunda-feira) → `[{ semana, total, xp, principais }]` |

---

## Recompensas — `/api/recompensas`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/recompensas?perfilId=X` | Recompensas **ativas** na loja do perfil (ordenadas por preço) |
| GET | `/recompensas/catalogo?perfilId=X` | Catálogo completo + flags `ativo`/`bloqueado` + `classeIds` |
| POST | `/recompensas` | Cria definição + ativa no perfil |
| PUT | `/recompensas/{id}` | Edita a definição |
| DELETE | `/recompensas/{id}` | Exclui a definição (ativações em cascata) |
| POST | `/recompensas/{id}/ativar?perfilId=X` | Ativa na loja do perfil |
| POST | `/recompensas/{id}/desativar?perfilId=X` | Desativa da loja |
| POST | `/recompensas/{id}/resgatar?perfilId=X` | Gasta moedas, valida requisito de atributo, **adiciona ao inventário** |

---

## Inventário — `/api/inventario`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/inventario?perfilId=X` | Lista itens (mais recentes primeiro) |
| POST | `/inventario/{id}/usar?perfilId=X` | Marca item como usado |

---

## Atributos — `/api/atributos`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/atributos` | Lista os 6 atributos |

---

## Pontos de Atributo — `/api/pontosatributos`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/pontosatributos?perfilId=X` | Lista os pontos persistidos por atributo `[{ atributoId, total }]` |

> Incrementado automaticamente ao completar hábitos e missões. Usado na página de Status e na validação de recompensas com requisito de atributo.

---

## Snapshots de atributos — `/api/snapshots`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/snapshots/anterior?perfilId=X` | Snapshot anterior (p/ comparar evolução) |
| POST | `/snapshots/salvar?perfilId=X` | Salva pontos atuais `[{ atributoId, pontos }]` |

---

## Diário de conquistas — `/api/diarioacoes`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/diarioacoes?perfilId=X` | Feed de ações (níveis, hábitos, missões, lootbox, recompensas) |

> **Expiração automática (v0.12):** `DiarioLimpezaService` (BackgroundService) roda toda meia-noite UTC e exclui entradas com `Data < UtcNow - 24h` via `ExecuteDeleteAsync`. Sem endpoint — operação interna.

---

## Experimentos — `/api/experimentos`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/experimentos?perfilId=X` | Lista (com `Dias`) |
| POST | `/experimentos` | Cria `{ perfilId, titulo, descricao, duracaoDias }` |
| DELETE | `/experimentos/{id}` | Exclui |
| POST | `/experimentos/{id}/dia` | Marca o dia de hoje (encerra ao completar a duração) |
| POST | `/experimentos/{id}/converter?perfilId=X` | Converte em `BomHabito` (10 XP, diário) |

---

## Histórico XP — `/api/perfil/{id}/historico` *(HistoricoController)*

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/perfil/{id}/historico` | Série histórica de XP |
| POST | `/perfil/{id}/historico/upsert` | Insere/atualiza `{ xpHoje, nivel, moedas, hora }` |

---

## Convenções

- **Autenticação:** quase tudo exige `Authorization: Bearer <jwt>`. Públicas: `/auth/*`, `/classes`, `/atributos`. Sem token → `401`; perfil de outra conta → `403`.
- **Escopo por perfil:** quase tudo exige `?perfilId=X` (e o backend confirma que o perfil pertence ao usuário do token).
- **Erros:** `400` (regra de negócio — ex.: "Moedas insuficientes", "cooldown", "XP insuficiente"), `401` (token ausente/inválido), `403` (perfil alheio), `404` (não encontrado).
- **Diário automático:** ações relevantes geram uma `DiarioAcao` no backend, sem chamada extra do frontend.
