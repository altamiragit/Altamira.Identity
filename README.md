<p align="center">
  <h1 align="center">Altamira.Identity</h1>
  <p align="center">
    <strong>Multi-tenant identity management for .NET 9 SaaS applications</strong>
  </p>
  <p align="center">
    <img src="https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 9" />
    <img src="https://img.shields.io/badge/Azure%20Entra%20ID-0078D4?style=flat-square&logo=microsoftazure&logoColor=white" alt="Azure Entra ID" />
    <img src="https://img.shields.io/badge/EF%20Core-9.0-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="EF Core 9" />
    <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
    <img src="https://img.shields.io/badge/License-MIT-green?style=flat-square" alt="MIT License" />
    <img src="https://img.shields.io/github/stars/altamiragit/Altamira.Identity?style=flat-square" alt="Stars" />
  </p>
</p>

---

A production-ready, plug-and-play identity system that handles **user provisioning**, **role-based access control**, **tenant isolation**, and **audit logging** for multi-tenant SaaS applications. Built on .NET 9, Azure Entra ID, and Entity Framework Core.

Stop rebuilding identity infrastructure for every project. Drop this in and focus on your product.

## Features

- **Zero-friction user onboarding** - Users are auto-provisioned on first Azure Entra ID login. No manual account creation, no invitation flows needed.
- **True multi-tenancy** - Every user, role, and query is scoped to a tenant. Data isolation is enforced at the infrastructure level, not just the application level.
- **Hierarchical RBAC** - Three-tier role system (SuperAdmin > TenantAdmin > User) with policy-based authorization on every endpoint.
- **Complete audit trail** - Every login, role change, and tenant provisioning is logged with user context, timestamps, and IP addresses.
- **Clean Architecture** - Four-layer design (Core > Application > Infrastructure > API) with strict dependency rules and zero circular references.
- **Multi-tenant resolution** - Resolve tenants via HTTP header, subdomain, or JWT claim. Configurable per environment.
- **Cross-platform samples** - Blazor Server and .NET MAUI sample apps included with full authentication wiring.
- **Idempotent operations** - Role assignment and revocation are safe to retry. No duplicate errors, no side effects.

## Quick Start

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (LocalDB, Express, or full instance)
- [Azure Entra ID tenant](https://learn.microsoft.com/en-us/entra/fundamentals/create-new-tenant) with app registrations

### 1. Clone and configure

```bash
git clone https://github.com/altamiragit/Altamira.Identity.git
cd Altamira.Identity
```

### 2. Set up Azure Entra ID

You'll need **three app registrations** in Azure Portal:

<details>
<summary><strong>Identity API registration</strong></summary>

1. Azure Portal > Microsoft Entra ID > App registrations > **New registration**
2. Name: `Altamira Identity API`
3. Supported account types: Single tenant (or multitenant as needed)
4. **Expose an API**:
   - Set Application ID URI: `api://{CLIENT_ID}`
   - Add scope: `access_as_user` (Admins and users can consent)
5. Note the **Client ID** and **Tenant ID**

</details>

<details>
<summary><strong>Blazor Web App registration</strong></summary>

1. New registration: `Altamira Identity Blazor`
2. Redirect URI: `https://localhost:{PORT}/signin-oidc` (Web platform)
3. **API permissions**: Add `api://{API_CLIENT_ID}/access_as_user`
4. **Certificates & secrets**: Create a client secret
5. Note the **Client ID** and **Client Secret**

</details>

<details>
<summary><strong>MAUI App registration</strong></summary>

1. New registration: `Altamira Identity MAUI`
2. Platform: **Mobile and desktop applications**
3. Redirect URIs:
   - `msal{CLIENT_ID}://auth` (iOS/Android)
   - `https://login.microsoftonline.com/common/oauth2/nativeclient` (Windows)
4. **API permissions**: Add `api://{API_CLIENT_ID}/access_as_user`
5. Note the **Client ID**

</details>

### 3. Configure the application

**API** - `src/Altamira.Identity.Api/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "IdentityDb": "Server=(localdb)\\mssqllocaldb;Database=AltamiraIdentity;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "Domain": "yourdomain.onmicrosoft.com",
    "TenantId": "<your-tenant-id>",
    "ClientId": "<your-api-client-id>",
    "Audience": "api://<your-api-client-id>"
  }
}
```

**Blazor** - `samples/Altamira.Identity.Blazor/appsettings.json`:
```json
{
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "Domain": "yourdomain.onmicrosoft.com",
    "TenantId": "<your-tenant-id>",
    "ClientId": "<your-blazor-client-id>",
    "ClientSecret": "<your-client-secret>",
    "CallbackPath": "/signin-oidc"
  },
  "IdentityApi": {
    "BaseUrl": "https://localhost:7001"
  }
}
```

**MAUI** - Update `samples/Altamira.Identity.Maui/MsalConfig.cs` with your MAUI client ID, tenant ID, and API scope.

> **Security tip:** Use [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) to keep credentials out of source control:
> ```bash
> cd src/Altamira.Identity.Api
> dotnet user-secrets set "AzureAd:TenantId" "<your-tenant-id>"
> dotnet user-secrets set "AzureAd:ClientId" "<your-client-id>"
> ```

### 4. Create the database

```bash
dotnet ef database update \
  --project src/Altamira.Identity.Infrastructure \
  --startup-project src/Altamira.Identity.Api
```

> Or just start the API in Development mode — it auto-migrates on startup.

### 5. Run

```bash
# Start the API (https://localhost:7001, Swagger at /swagger)
dotnet run --project src/Altamira.Identity.Api

# Start the Blazor sample (in a second terminal)
dotnet run --project samples/Altamira.Identity.Blazor
```

## Architecture

```
                    +---------------------------+
                    |     Client Applications   |
                    |  (Blazor, MAUI, SPA, etc) |
                    +-------------+-------------+
                                  |
                           OIDC / Bearer Token
                                  |
                    +-------------v-------------+
                    |   Altamira.Identity.Api    |     Minimal API endpoints
                    |   POST /provision          |     JWT validation
                    |   GET  /me                 |     Swagger docs
                    +-------------+-------------+
                                  |
                    +-------------v-------------+
                    | Altamira.Identity.         |     Business logic
                    |       Application          |     DTOs & mapping
                    |                            |     Orchestration services
                    +-------------+-------------+
                                  |
          +-----------------------+-----------------------+
          |                                               |
+---------v-----------+                      +------------v-----------+
| Altamira.Identity.  |                      | Altamira.Identity.     |
|        Core         |                      |    Infrastructure      |
| Entities            |                      | EF Core DbContext      |
| Interfaces          |                      | Repositories           |
| Enums               |                      | Auth handlers          |
| (zero dependencies) |                      | Audit logger           |
+---------------------+                      | Tenant middleware      |
                                              +------------+-----------+
                                                           |
                                                      SQL Server
```

### Project Structure

```
Altamira.Identity/
|
+-- src/
|   +-- Altamira.Identity.Core/            # Domain entities, interfaces (zero NuGet deps)
|   +-- Altamira.Identity.Application/     # Use cases, services, DTOs, exceptions
|   +-- Altamira.Identity.Infrastructure/  # EF Core, Entra auth, audit logger
|   +-- Altamira.Identity.Api/             # Minimal API host, endpoints, middleware
|
+-- samples/
|   +-- Altamira.Identity.Blazor/          # Blazor Server demo app (OIDC)
|   +-- Altamira.Identity.Maui/            # .NET MAUI demo app (MSAL)
|
+-- tests/
    +-- Altamira.Identity.Tests/           # xUnit + NSubstitute + FluentAssertions
```

## API Reference

All endpoints are under `/api/identity`. Authentication required on all routes.

| Method | Route | Auth Policy | Description |
|--------|-------|-------------|-------------|
| `POST` | `/provision` | AnyUser | Auto-provision or update user on login |
| `GET` | `/me` | AnyUser | Get current authenticated user profile |
| `GET` | `/tenants/{tenantId}/users` | TenantAdmin + SameTenant | List all users in a tenant |
| `POST` | `/tenants/{tenantId}/users/{userId}/roles` | TenantAdmin + SameTenant | Assign a role to a user |
| `DELETE` | `/tenants/{tenantId}/users/{userId}/roles/{role}` | TenantAdmin + SameTenant | Revoke a role from a user |
| `POST` | `/tenants` | SuperAdmin | Create a new tenant |
| `GET` | `/tenants` | SuperAdmin | List all active tenants |

## How It Works

### User Provisioning Flow

When a user logs in for the first time, they're automatically provisioned:

```
User signs in via Azure Entra ID
         |
         v
POST /api/identity/provision
         |
         +-- User exists?
         |     Yes --> Update LastLoginAt, audit "UserLogin", return profile
         |
         +-- New user?
               |
               +-- Resolve tenant (by slug or Entra Tenant ID)
               +-- Create AppUser with default "User" role
               +-- Audit "UserProvisioned" with IP address
               +-- Return profile
```

### Multi-Tenant Resolution

Tenant is resolved via middleware in this order of precedence:

| Priority | Source | Example |
|----------|--------|---------|
| 1 | `X-Tenant-Slug` header | `X-Tenant-Slug: acme-corp` |
| 2 | Subdomain | `acme-corp.yourapp.com` |
| 3 | JWT claim | `tenant_slug` in the token |

The `SameTenant` authorization policy ensures users can only access resources within their tenant. SuperAdmins bypass tenant restrictions.

### Data Model

```
+----------------+       +----------------+       +----------------+
|    Tenants     |       |     Users      |       |   UserRoles    |
+----------------+       +----------------+       +----------------+
| Id (PK)        |<---+  | Id (PK)        |<---+  | UserId (PK,FK) |
| Name           |    |  | EntraObjectId* |    |  | Role (PK)      |
| Slug (unique)  |    +--| TenantId (FK)  |    +--| AssignedAt     |
| EntraTenantId  |       | Email*         |       | AssignedBy     |
| IsActive       |       | DisplayName    |       +----------------+
| ProvisionedAt  |       | IsActive       |
+----------------+       | CreatedAt      |       +----------------+
                          | LastLoginAt    |       |   AuditLogs    |
                          +----------------+       +----------------+
                                                   | Id (PK)        |
                          * = has unique index      | UserId         |
                                                   | TenantId       |
                                                   | Action         |
                                                   | Detail         |
                                                   | IpAddress      |
                                                   | OccurredAt     |
                                                   +----------------+
```

### Role Hierarchy

| Role | Scope | Manage Users | Manage Roles | Manage Tenants |
|------|-------|:------------:|:------------:|:--------------:|
| **SuperAdmin** | Global | All tenants | All roles | Create & list |
| **TenantAdmin** | Own tenant | View users | Assign `User` only | No |
| **User** | Own tenant | Self only | No | No |

## Testing

```bash
dotnet test
```

Tests cover:
- **User provisioning** - new user creation, existing user login updates, unknown tenant error handling
- **Role management** - assignment, revocation, permission boundaries, cross-tenant prevention, idempotency
- **Tenant provisioning** - duplicate slug conflict detection, valid creation flow

Built with **xUnit**, **NSubstitute**, and **FluentAssertions**.

## Tech Stack

| Component | Technology |
|-----------|-----------|
| Runtime | .NET 9 |
| API | ASP.NET Core Minimal APIs |
| Authentication | Microsoft.Identity.Web, JWT Bearer |
| Identity Provider | Azure Entra ID |
| ORM | Entity Framework Core 9 |
| Database | SQL Server |
| Testing | xUnit, NSubstitute, FluentAssertions |
| Blazor Sample | Blazor Server + OpenID Connect |
| Mobile Sample | .NET MAUI + MSAL.NET |

## Adding a New Tenant

Only SuperAdmin users can provision tenants:

```bash
curl -X POST https://localhost:7001/api/identity/tenants \
  -H "Authorization: Bearer {TOKEN}" \
  -H "Content-Type: application/json" \
  -d '{"name": "Acme Corp", "slug": "acme-corp"}'
```

## Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Write tests for your changes
4. Ensure all tests pass (`dotnet test`)
5. Commit your changes (`git commit -m 'Add amazing feature'`)
6. Push to the branch (`git push origin feature/amazing-feature`)
7. Open a Pull Request

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.

---

<p align="center">
  Built by <a href="https://github.com/altamiragit">Altamira</a>
</p>
