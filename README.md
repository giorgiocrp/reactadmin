# ReactAdmin

Applicazione fullstack con **React 19** (frontend) e **.NET 9** (backend monolite modulare).

## Architettura

```
src/
├── backend/
│   ├── ReactAdmin.Api/              # Host Kestrel
│   ├── ReactAdmin.Modules.Auth/     # Bounded context Auth (vertical slices)
│   └── ReactAdmin.Shared/
└── frontend/
    └── react-admin-web/             # React 19 + Vite + MUI
```

### Autenticazione

1. **Sviluppo**: login mock con utenti `admin`, `manager`, `user` (simulazione AD)
2. **Produzione**: Windows Authentication (Negotiate) + lookup LDAP
3. Gruppi AD mappati a ruoli nel database
4. Ruoli associati a permessi
5. JWT (15 min) + refresh token (7 giorni, cookie HttpOnly)

## Prerequisiti

- .NET 9 SDK
- Node.js 20+ (richiesto per Vite 6 e React 19)
- SQL Server o SQL Server LocalDB (Windows)
- Docker (opzionale, per SQL Server container)

## Avvio rapido

### 1. Database

**Opzione A — SQL Server LocalDB** (predefinito in sviluppo, Windows):

La connection string in `appsettings.Development.json` usa `(localdb)\mssqllocaldb`.

**Opzione B — Docker:**

```bash
docker compose up -d
```

Usa la connection string in `appsettings.json` (`localhost,1433`).

### 2. Backend

```bash
cd src/backend
dotnet run --project ReactAdmin.Api
```

API: `http://localhost:5000` — Swagger: `http://localhost:5000/swagger`

### 3. Frontend

```bash
cd src/frontend/react-admin-web
npm install
npm run dev
```

App: `http://localhost:5173`

## Utenti mock (sviluppo)

| Username | Gruppi AD simulati | Ruolo |
|----------|-------------------|-------|
| `admin` | DOMAIN\\Admins, DOMAIN\\App-Admins | Administrator |
| `manager` | DOMAIN\\App-Managers | Manager |
| `user` | DOMAIN\\App-Users | User |

## API principali

| Endpoint | Descrizione |
|----------|-------------|
| `POST /api/auth/login` | Login → JWT |
| `GET /api/auth/me` | Profilo utente corrente |
| `POST /api/auth/refresh` | Rinnova access token |
| `POST /api/auth/logout` | Revoca refresh token |
| `GET /api/roles` | Elenco ruoli |
| `GET /api/permissions` | Elenco permessi |
| `GET /api/ad-group-mappings` | Mappature gruppi AD |

## Configurazione

Modifica `src/backend/ReactAdmin.Api/appsettings.json`:

- `ConnectionStrings:DefaultConnection` — SQL Server
- `Jwt:Secret` — chiave segreta (min. 32 caratteri in produzione)
- `ActiveDirectory` — dominio e LDAP path (produzione)

## Note produzione

- Implementare `LdapActiveDirectoryService` per lookup AD reale
- Usare HTTPS e cookie `Secure` per il refresh token
- Configurare CORS con l'origine del frontend di produzione
- Cambiare la password SA di SQL Server e il JWT secret
