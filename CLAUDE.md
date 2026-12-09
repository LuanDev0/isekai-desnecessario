# Isekai Desnecessário — Instruções para o Claude

> Documentação completa em [`docs/`](docs/README.md) — arquitetura, banco, API, mecânicas e frontend.

## Stack (referência rápida)
- **Backend:** ASP.NET Core 10 + EF Core + SQLite — porta `5008` (`backend/IsekaiDesnecessario.API/`)
- **Frontend:** Angular 19 (standalone) — porta `4200` (`frontend/isekai-desnecessario-app/`)
- **Banco:** SQLite em `backend/IsekaiDesnecessario.API/dados/isekai.db` (fora do git; backup = copiar `dados/`)
- **Uso diário:** `iniciar.bat` → API serve o front compilado em `http://localhost:5008` (acessível na rede de casa via `liberar-rede.ps1`)
- **App 100% local e pessoal:** sem nuvem, sem login externo (usuário + senha local), sem papéis/VIP/grupos — não reintroduzir multiplataforma sem pedido explícito

## Git e versionamento
- **Branch:** toda alteração sobe **sempre** na branch `temp-luan-casa` — nunca commitar/pushar direto na `main`.
- **Antes de subir:** perguntar se quer (a) commitar/pushar agora ou (b) continuar. Só commitar/pushar após o "ok".
- **Documentação antes do commit:** varrer todos os arquivos de `docs/` e o `CLAUDE.md` e atualizar qualquer divergência. Commitar tudo junto.
- **Versionamento (SemVer):** toda subida muda a versão nos quatro lugares:
  - `backend/IsekaiDesnecessario.API/IsekaiDesnecessario.API.csproj` → `<Version>`
  - `frontend/isekai-desnecessario-app/package.json` → `"version"`
  - `frontend/isekai-desnecessario-app/src/environments/environment.ts` → `version` (exibida na tela de cadastro)
  - `frontend/isekai-desnecessario-app/src/environments/environment.prod.ts` → `version`
  - `patch` (fix/refactor/docs) · `minor` (feature nova compatível) · `major` (quebra compatibilidade)

## Código backend
- **Antes de gerar ou alterar código backend**, consultar [`docs/SKILLS.md`](docs/SKILLS.md) — checklist, padrões EF Core, tratamento de erros e convenções de nomenclatura.
- **Não aplicar Clean Architecture nem CQRS** sem pedido explícito — o projeto ainda usa Controllers direto com `AppDbContext`. Evoluir incrementalmente, uma feature por vez.
- **Idioma:** nomes de domínio em **português** (`Perfil`, `Habito`, `Missao`, `Recompensa`); termos técnicos em **inglês** (`Repository`, `Handler`, `Service`, `Command`, `Query`).

## Notas de ambiente (Windows)
- Pare o `dotnet run` antes de `dotnet build`/`dotnet ef` — o processo trava o `.exe`.
- Migrations são aplicadas sozinhas no `dotnet run` (`Database.Migrate()`).
- Depois de mexer no Angular, `iniciar.bat build` recompila o front servido na 5008.
- SQLite é UTF-8 — emoji em INSERT manual não precisa de prefixo.
