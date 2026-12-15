# 📖 Documentação — Isekai Desnecessário

> RPG **habit tracker**: transforme sua rotina numa aventura. Ganhe XP, suba de nível e rank, complete missões, junte moedas e troque por recompensas reais. Nenhum caminhão-kun necessário.

---

## Índice

| Documento | Conteúdo |
|-----------|----------|
| [ARQUITETURA.md](ARQUITETURA.md) | Stack, estrutura de pastas, como rodar |
| [BANCO-DE-DADOS.md](BANCO-DE-DADOS.md) | Modelos, tabelas, relacionamentos e migrations |
| [API.md](API.md) | Todos os endpoints REST |
| [MECANICAS.md](MECANICAS.md) | Regras do jogo: XP, ranks, atributos, classes, lootbox, missões, hábitos, experimentos |
| [FRONTEND.md](FRONTEND.md) | Páginas, componentes, serviços e rotas |
| [SKILLS.md](SKILLS.md) | Boas práticas de código C#/.NET — checklist antes de gerar/alterar código no backend |

---

## Visão geral

**Isekai Desnecessário** é um app de produtividade gamificado de uso pessoal. O jogador cria um **herói** (perfil) e usa a rotina real para evoluí-lo:

- **Bons hábitos** dão XP ao serem completados.
- **Maus hábitos** tiram XP ao serem registrados.
- **Missões** (principais, secundárias e desafios) dão XP **e moedas**.
- **Moedas** são gastas em **recompensas** (prazeres reais que o jogador define para si).
- **Atributos** (6) refletem em que áreas da vida o jogador está evoluindo.
- **Classes** (6) dão identidade ao herói, cada uma ligada a um atributo.
- **Lootbox** diária premia quem acumula bastante XP no dia.

O progresso sobe **nível → rank → título**, do rank H ao SSS.

---

## Stack

- **Backend:** ASP.NET Core 10 (Web API) + Entity Framework Core + **SQLite** (um arquivo em `dados/isekai.db`)
- **Frontend:** Angular 19 (standalone components)
- **Auth:** usuário + senha local, JWT (`[Authorize]` nas rotas de dados), com opção "manter conectado"
- **Hospedagem:** nenhuma — roda só no PC, acessível pela rede de casa

## Rodando rápido

```powershell
.\iniciar.bat     # compila o front (1ª vez), sobe a API e abre http://localhost:5008
```

Para desenvolver com hot reload (`dotnet run` + `npm start`) e para liberar o acesso pelo notebook, veja [ARQUITETURA.md](ARQUITETURA.md).

---

## Estado do projeto

- ✅ Núcleo do jogo (perfis, hábitos, missões, recompensas, inventário, lootbox, atributos, classes, experimentos)
- ✅ **v1.0 — app local e pessoal:** saiu da nuvem (Railway), do PostgreSQL e do login Google. Agora é SQLite + usuário/senha, com um processo só servindo API e front na porta 5008.
- ✅ **Autenticação** — usuário + senha (BCrypt), JWT com chave gerada localmente, sessão de 30 dias com "manter conectado" (12h sem), checagem de dono por perfil contra IDOR, guards no frontend (`authGuard`/`guestGuard`).
- ✅ **Catálogo único** — qualquer conta cria, edita e exclui hábitos, missões e recompensas; cada perfil ativa o que quiser. (Os antigos papéis VIP/Moderador/Admin, catálogo global × privado e fluxo de aprovação foram removidos.)
- ✅ **Responsividade** — as páginas se adaptam a telas pequenas (útil abrindo pelo celular/notebook na rede de casa).
- ❌ Removidos na v1.0: Grupos, assinatura VIP, notificações, aprovações, app mobile (Capacitor/Play Store), Docker e deploy no Railway.

> **Fonte da verdade:** o código sempre vence esta documentação. Se algo divergir, o comportamento real está nos arquivos `.cs`/`.ts` referenciados em cada seção.
