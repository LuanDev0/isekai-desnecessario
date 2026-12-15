# 🏗️ Arquitetura

O Isekai Desnecessário roda **100% local**, num único PC: sem nuvem, sem banco de terceiros, sem login externo. O PC que roda o app guarda os dados; outros aparelhos da rede de casa (ex.: o notebook) só acessam pelo navegador.

## Stack

| Camada | Tecnologia |
|--------|-----------|
| Backend | ASP.NET Core 10 — Web API (controllers) |
| ORM | Entity Framework Core (provider SQLite) |
| Banco | SQLite — um arquivo (`dados/isekai.db`) |
| Frontend | Angular 19 — standalone components, signals |
| Auth | Usuário + senha (BCrypt) → JWT assinado com chave local |
| HTTP | `HttpClient` (frontend) ↔ REST/JSON (backend) |
| Docs API | Swagger / Swagger UI |

---

## Estrutura de pastas

```
Isekai-Desnecessario/
├── iniciar.bat                       # ▶ sobe o app em http://localhost:5008 (uso diário)
├── liberar-rede.ps1                  # libera a porta 5008 na rede privada (rodar 1x como admin)
├── Launcher/                         # app WinForms com botão "Iniciar" (chama o iniciar.bat)
├── IsekaiDesnecessario.slnx          # solução .NET
├── CLAUDE.md                         # contexto curto p/ assistentes
├── docs/                             # 📖 esta documentação
│
├── backend/
│   └── IsekaiDesnecessario.API/
│       ├── Program.cs                # bootstrap, DI, JWT, SQLite, serve o front compilado
│       ├── Controllers/              # endpoints REST (13 + ApiControllerBase)
│       ├── Models/                   # entidades EF
│       ├── Services/                 # Xp, Lootbox, Missao, Auth (+ ChaveJwt), PontosAtributo, DiarioLimpeza
│       ├── Data/AppDbContext.cs      # DbContext + seed (atributos, classes, tipos de missão)
│       ├── Migrations/               # migrations EF (SQLite, começam em "Inicial")
│       └── dados/                    # 🔒 NÃO versionada: isekai.db + jwt.key
│
└── frontend/
    └── isekai-desnecessario-app/
        ├── src/app/
        │   ├── app.routes.ts         # rotas
        │   ├── models/models.ts      # interfaces TypeScript (espelham os Models C#)
        │   ├── services/             # api, profile, auth, auth.interceptor, auth.guard, language
        │   ├── components/           # navbar, profile-selector, icon
        │   └── pages/                # 11 páginas (dashboard, missoes, loja, ...)
        ├── dist/                     # build de produção (gerado pelo iniciar.bat / npm run build)
        ├── public/                   # favicon.ico, icon-256.png
        └── scripts/gen-favicon.mjs   # gerador procedural do favicon
```

---

## Dois modos de rodar

| Modo | Para quê | Como | Endereço |
|------|----------|------|----------|
| **Uso diário** | Usar o app | `iniciar.bat` (ou o Launcher) | `http://localhost:5008` |
| **Desenvolvimento** | Programar com hot reload | `dotnet run` + `npm start` | `http://localhost:4200` (front) → `:5008` (API) |

No **uso diário**, a API serve o Angular já compilado (`dist/isekai-desnecessario/browser`) na mesma porta — um processo só. O `iniciar.bat` compila o front apenas se ainda não existir; depois de mexer em código Angular, rode `iniciar.bat build` para recompilar. Mudanças no backend são recompiladas sozinhas pelo `dotnet run`.

A base da API vem do **environment**:
- `environment.ts` (dev): `http://localhost:5008/api`
- `environment.prod.ts` (build): `/api` — relativo, por isso funciona tanto em `localhost` quanto pelo IP do PC na rede.

### Acesso pela rede de casa (notebook)

1. A API escuta em `0.0.0.0:5008` (`launchSettings.json`).
2. Rode **uma vez**, como Administrador: `liberar-rede.ps1` — cria a regra de firewall só para **redes privadas** e mostra o endereço a usar.
3. No notebook: `http://<IP-do-PC>:5008` ou `http://<NOME-DO-PC>:5008`.

O PC precisa estar ligado e com o app rodando. Em Wi-Fi público (perfil "Público") a porta continua fechada.

---

## Configuração relevante (Program.cs)

- **Pasta de dados:** `dados/` (relativa ao projeto da API; configurável em `Dados:Pasta`). Contém o banco e a chave do JWT. **Backup = copiar essa pasta.**
- **Banco:** `UseSqlite("Data Source=dados/isekai.db")`. `Database.Migrate()` roda na inicialização — cria o banco do zero na primeira vez e aplica migrations novas depois de um `git pull`.
- **Autenticação:** JWT Bearer. A chave de assinatura (`dados/jwt.key`) é gerada aleatoriamente no primeiro uso pela classe `ChaveJwt` — nenhum segredo versionado. Apagar o arquivo desloga todo mundo.
- **Front compilado:** se `dist/.../browser/index.html` existir, é servido com `UseDefaultFiles`/`UseStaticFiles` + `MapFallbackToFile("index.html")` (rotas do Angular). O `index.html` sai com `Cache-Control: no-cache`, para o navegador pegar o build novo sem Ctrl+F5; os `.js`/`.css` têm hash no nome e seguem em cache. Sem build, a API sobe normalmente e loga um aviso.
- **CORS:** permissivo — só é usado no modo desenvolvimento (porta 4200 → 5008).
- **Upload:** limite de **5 MB**; a foto é gravada no banco em base64 (`Perfil.FotoUrl` = `data:...`).
- **DI:** `XpService`, `LootboxService`, `MissaoService`, `AuthService`, `PontosAtributoService` (Scoped), `ChaveJwt` (Singleton), `DiarioLimpezaService` (hosted).
- **Health check:** `GET /health` retorna `healthy`.

---

## Como rodar

### Pré-requisitos
- .NET SDK 10
- Node.js + npm (só para compilar o front)

Nada de banco para instalar.

### Uso diário
```powershell
.\iniciar.bat          # abre http://localhost:5008 sozinho
.\iniciar.bat build    # idem, recompilando o front antes
```

### Desenvolvimento
```bash
# Backend (porta 5008)
cd backend/IsekaiDesnecessario.API
dotnet run

# Frontend (porta 4200, hot reload)
cd frontend/isekai-desnecessario-app
npm install
npm start
```

> ⚠️ O processo `IsekaiDesnecessario.API` **trava o .exe** enquanto roda. Pare o `dotnet run` antes de `dotnet build` ou `dotnet ef`.

### Nova migration
```bash
cd backend/IsekaiDesnecessario.API
dotnet ef migrations add NomeDaMudanca
```
Ela é aplicada sozinha no próximo `dotnet run`.

---

## Fluxo de uma requisição

```
[Angular page] → ApiService (HttpClient)
      │  GET/POST /api/...   (Authorization: Bearer <jwt>)
      ▼
[Controller] ─ valida + checa dono do perfil ─→ [Service: Xp/Lootbox/Missao/Auth]
      │                                   │
      ▼                                   ▼
[AppDbContext] ←──────── EF Core ─────────┘
      │
      ▼
[SQLite: dados/isekai.db]
```

O frontend guarda o **token** (em `localStorage` com "manter conectado", senão em `sessionStorage`) e o **perfil ativo**; todo o resto vem da API a cada navegação.
