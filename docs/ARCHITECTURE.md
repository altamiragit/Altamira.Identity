# Architecture

## Dependency Diagram

```
                    ┌──────────────────┐
                    │   Blazor Server   │
                    │   (Web Demo)      │
                    └────────┬─────────┘
                             │
┌──────────┐    ┌────────────┴──────────┐    ┌──────────────┐
│   MAUI   │    │   Altamira.Identity   │    │    Tests     │
│  (Mobile)├───►│       .Api            │    │  (xUnit)     │
└──────────┘    └────────────┬──────────┘    └──────┬───────┘
                             │                      │
                    ┌────────┴──────────┐           │
                    │  Infrastructure   │◄──────────┘
                    │  (EF, Entra, Auth)│
                    └────────┬──────────┘
                             │
                    ┌────────┴──────────┐
                    │   Application     │◄──── MAUI (direct ref)
                    │  (Services, DTOs) │◄──── Tests (direct ref)
                    └────────┬──────────┘
                             │
                    ┌────────┴──────────┐
                    │      Core         │
                    │ (Entities, IFaces)│
                    │  Zero NuGet deps  │
                    └───────────────────┘
```

## Clean Architecture Layers

### Core (Altamira.Identity.Core)
The innermost layer. Contains domain entities (`AppUser`, `Tenant`, `UserRole`, `AuditLog`) and interface contracts (`IUserRepository`, `ITenantRepository`, `IAuditLogger`, `ICurrentUserContext`). Has **zero external NuGet dependencies** — pure C# only. All other layers depend on Core, but Core depends on nothing.

### Application (Altamira.Identity.Application)
Contains use-case services that orchestrate business logic:
- **UserProvisioningService** — idempotent user creation on first Entra login
- **RoleService** — role assignment/revocation with permission checks
- **TenantProvisioningService** — SuperAdmin-only tenant creation
- **UserQueryService** — user lookups and tenant access validation

Also contains DTOs (`UserDto`, `TenantDto`, `ProvisionUserRequest`) and domain exceptions. Depends only on Core interfaces.

### Infrastructure (Altamira.Identity.Infrastructure)
Implements Core interfaces using concrete technologies:
- **IdentityDbContext** — EF Core with SQL Server, all indexes and relationships
- **UserRepository / TenantRepository** — EF Core implementations
- **HttpCurrentUserContext** — reads JWT claims from HttpContext, lazy-loads AppUser
- **AuditLogger** — writes audit logs, swallows exceptions
- **TenantAuthorizationHandler** — IDOR prevention via route-based tenant validation
- Entra ID JWT validation via `Microsoft.Identity.Web`

### API (Altamira.Identity.Api)
Minimal API host exposing identity endpoints under `/api/identity`. Includes:
- Tenant resolution middleware (header, subdomain, JWT claim)
- Global exception handling middleware (domain exceptions → ProblemDetails)
- Swagger/OpenAPI documentation

## Token Flow

```
┌─────────┐     ┌──────────┐     ┌──────────────┐     ┌──────────┐
│  Client  │────►│ Entra ID │────►│  Identity    │────►│   SQL    │
│(Blazor/  │     │  (IdP)   │     │    API       │     │  Server  │
│  MAUI)   │◄────│          │◄────│              │◄────│          │
└─────────┘     └──────────┘     └──────────────┘     └──────────┘
    │                │                   │
    │  1. OIDC/MSAL  │                   │
    │  redirect or   │                   │
    │  interactive   │                   │
    │  login         │                   │
    │◄───────────────│                   │
    │  2. Access     │                   │
    │  token (JWT)   │                   │
    │────────────────────────────────────►│
    │  3. API call with Bearer token      │
    │                                     │
    │                │  4. Validate JWT   │
    │                │  via OIDC metadata │
    │                │                    │
    │                │  5. Read oid claim │
    │                │  lookup/create user│
    │                │───────────────────►│
    │                │  6. Load roles     │
    │                │◄───────────────────│
    │◄────────────────────────────────────│
    │  7. Return UserDto with roles       │
```

### Step by step:

1. **Authentication**: Client (Blazor via OIDC, MAUI via MSAL) redirects user to Entra ID
2. **Token acquisition**: Entra issues a JWT access token scoped to the Identity API
3. **API call**: Client sends `Authorization: Bearer {token}` to any Identity API endpoint
4. **JWT validation**: `Microsoft.Identity.Web` validates the token using Entra OIDC metadata (no custom crypto)
5. **User resolution**: `HttpCurrentUserContext` reads the `oid` claim, looks up the `AppUser` in SQL
6. **Role loading**: User's roles are loaded from the `UserRoles` table (roles stored in SQL, never in Entra)
7. **Response**: API returns the user's profile and roles; authorization policies enforce access control
