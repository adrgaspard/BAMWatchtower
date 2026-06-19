---
description: "Use when creating or editing C# files, services, endpoints, DbContexts, migrations, or any file under src/. Covers modular monolith architecture, Result pattern, EF Core conventions, module structure, and host configuration."
applyTo: "backend/**"
---

# Backend — Conventions BAM Watchtower

## Architecture globale

Monolithe modulaire .NET (net10.0) avec orchestration Aspire.

```
BAMWatchtower.AppHost        — Aspire orchestrator (PostgreSQL, Migrator, API, frontend)
BAMWatchtower.ServiceDefaults — Telemetry, health checks partagés
BAMWatchtower.Migrator        — Worker qui applique les migrations EF Core puis quitte
src/
  BAMWatchtower.Host          — Point d'entrée ASP.NET Core (Program.cs)
  BAMWatchtower.Core          — Bibliothèque commune (Result<T>, Error, ICurrentUser)
  BAMWatchtower.Modules.Auth  — Module authentification (Identity, schéma "auth")
  BAMWatchtower.Modules.Towns — Module villes/merveilles (schéma "towns")
```

Nouveau domaine → nouveau module `BAMWatchtower.Modules.<Nom>` avec son propre DbContext et schéma PostgreSQL.

## Pattern Result — obligatoire dans les services

**Jamais d'exceptions métier.** Tous les services retournent `Result<T>` ou `Result`.

```csharp
// ✅ Correct
public async Task<Result<Town>> GetByIdAsync(Guid id)
{
    var town = await _db.Towns.FindAsync(id);
    return town is null
        ? Result<Town>.Failure(Error.NotFound("Town.NotFound", $"Ville {id} introuvable"))
        : Result<Town>.Success(town);
}

// ❌ Interdit
public async Task<Town> GetByIdAsync(Guid id)
{
    return await _db.Towns.FindAsync(id) ?? throw new NotFoundException();
}
```

Factory methods de `Error` :
- `Error.NotFound(code, message)`
- `Error.Validation(code, message)`
- `Error.Conflict(code, message)`
- `Error.Forbidden(code, message)`
- `Error.Unexpected(code, message)`

Convertir `Result` en réponse HTTP dans les endpoints (pas dans les services) :
```csharp
var result = await service.GetByIdAsync(id);
return result.IsSuccess
    ? Results.Ok(result.Value)
    : result.Error.Code.StartsWith("NotFound") ? Results.NotFound(result.Error) : Results.BadRequest(result.Error);
```

## Structure d'un module

```
BAMWatchtower.Modules.<Nom>/
  Domain/           — Entités EF Core (pas de logique dans les entités)
  Data/
    <Nom>DbContext.cs          — DbContext avec schéma dédié
    <Nom>DbContextFactory.cs   — IDesignTimeDbContextFactory pour les migrations EF
    Migrations/                — Migrations EF Core auto-générées
  Services/         — Logique métier, retournent Result<T>
  Extensions/
    <Nom>ModuleExtensions.cs   — AddXxxDbContext() + AddXxxModule() + MapXxxEndpoints()
```

### Règle critique : deux méthodes d'enregistrement

Chaque module expose **deux** méthodes d'extension :

| Méthode | Utilisée par | Contenu |
|---|---|---|
| `AddXxxDbContext(services, connStr)` | **Migrator** | DbContext uniquement |
| `AddXxxModule(services, connStr)` | **Host** | DbContext + services + Identity + etc. |

Cela évite les dépendances non satisfaites (ex: `IDataProtectionProvider`) dans le Migrator.

## EF Core — conventions

- Pas de repository. Injecter directement le DbContext dans les services.
- Chaque module a son propre schéma PostgreSQL (`modelBuilder.HasDefaultSchema("nom")`).
- Les migrations sont générées par module depuis `src/` :
  ```
  dotnet ef migrations add <Nom> --project BAMWatchtower.Modules.<X> --startup-project BAMWatchtower.Host
  ```
- Le Migrator applique les migrations via `MigrateSafeAsync` (vérifie `ExistsAsync` avant `MigrateAsync`).

## ICurrentUser — accès à l'utilisateur connecté

Dans les services qui ont besoin de l'identité de l'appelant :
```csharp
public class MyService(MyDbContext db, ICurrentUser currentUser) { }
```

`ICurrentUser` est défini dans `BAMWatchtower.Core` et implémenté dans `BAMWatchtower.Modules.Auth`.
Ne jamais accéder à `IHttpContextAccessor` directement dans un service.

## Host — règles Program.cs

- L'ordre d'enregistrement : `AddServiceDefaults` → modules (`AddXxxModule`) → auth cookie → CORS → `Build()` → middlewares → endpoints → `Run()`.
- Les endpoints de chaque module sont enregistrés via `app.MapXxxEndpoints()`.
- Pas de controller. Utiliser les **Minimal APIs** (`app.MapGroup`, `app.MapGet`, etc.).
- Les autorizations grossières (`[Authorize(Roles = "Admin")]`) se posent sur les endpoints dans le Host.
- La logique d'autorisation fine (ex: "l'utilisateur appartient-il à ce groupe ?") reste dans les services via `ICurrentUser` et retourne `Error.Forbidden(...)`.

## Aspire AppHost

- PostgreSQL avec `WithDataVolume("bamwatchtower-postgres-data")` pour la persistance locale.
- Migrator : `WaitFor(postgres)` + l'API fait `WaitForCompletion(migrator)`.
- Frontend NPM : `AddNpmApp("frontend", "../frontend").WithReference(api).WithHttpEndpoint(targetPort: 5173, env: "PORT")`.

## Conventions de nommage

| Élément | Convention |
|---|---|
| DbContext | `<Module>DbContext` |
| Entité | Nom du domaine au singulier (`Town`, `WonderHunt`) |
| Service | `<Entité>Service` |
| Extension host | `<Module>ModuleExtensions` |
| Extension endpoints | `<Module>EndpointsExtensions` |
| Schéma PostgreSQL | Lowercase snake : `auth`, `towns` |
| Codes d'erreur | `"Domaine.Raison"` ex: `"Town.NotFound"`, `"Auth.InvalidCredentials"` |

## Target framework

Tous les projets ciblent **net10.0**. Ne pas utiliser net9.0 ni net8.0 — incompatible avec les versions des packages NuGet utilisés (EF Core 10, Npgsql 10, Identity 10, Aspire 9).
