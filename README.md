# StangaNetLib.Core

[![.NET CI](https://github.com/StangaNet/StangaNetLib.Core/actions/workflows/main.yml/badge.svg)](https://github.com/StangaNet/StangaNetLib.Core/actions/workflows/main.yml)
![NuGet](https://img.shields.io/badge/nuget-2.1.0-blue)
![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)

StangaNetLib.Core is a lightweight foundation for Clean Architecture and Domain-Driven Design (DDD) in .NET. It provides essential primitives for robust, testable domain models: `Result<T>`, entities, aggregate roots, specifications, guards, and more.

## Design Philosophy

- **Domain-Centric**: Aggregate roots, domain events, and the Specification pattern.
- **Minimal dependencies**: Only `Microsoft.Extensions.Options` (for `SettingsValidatorBase`); everything else is BCL.
- **Architectural Integrity**: Result pattern, guard clauses, and Unit of Work / repository ports.
- **Modern Standards**: .NET 10.0 and 11.0, nullable reference types, documented public API.

## Installation

The package is hosted on **GitHub Packages**.

```xml
<!-- NuGet.config — add the GitHub Packages source -->
<configuration>
  <packageSources>
    <add key="github" value="https://nuget.pkg.github.com/StangaNet/index.json" />
  </packageSources>
</configuration>
```

```xml
<!-- .csproj -->
<PackageReference Include="StangaNetLib.Core" Version="2.1.0" />
```

## Supported frameworks

| Package version | Target frameworks | Status |
|---|---|---|
| 2.x | `net10.0`, `net11.0` | Active |
| 1.x (last: 1.0.1) | `net8.0`, `net9.0`, `net10.0` | Deprecated — no further updates, including security fixes |

.NET 8 and .NET 9 reached end of support on November 10, 2026. Projects that still target them can keep using `StangaNetLib.Core` 1.0.1; every new release targets .NET 10 and .NET 11 only.

See [CHANGELOG.md](./CHANGELOG.md) for release history.

## How it's built

The 1.x line of this library was written by hand. From 2.0.0, it is developed together with several AI models (cloud-hosted and locally-run), and every change is reviewed by the maintainer before a release.

The 2.x line is an experimental environment: Semantic Versioning is respected, but the library is not guaranteed for critical production use. See [AI in StangaNet development](https://github.com/StangaNet/.github/blob/main/AI.md).

---

## Core Components

*The library is organized into functional namespaces. For implementation details, refer directly to the source code.*

| Namespace | Core Components | Purpose |
| :--- | :--- | :--- |
| `StangaNetLib.Core.Common` | `Entity<TId>`, `AggregateRoot<TId>`, `Result<T>`, `Error`, `ErrorDetails`, `IUnitOfWork` | DDD primitives and functional outcome patterns. |
| `StangaNetLib.Core.Events` | `DomainEvent`, `IDomainEventDispatcher`, `IDomainEventHandler<T>` | Domain event lifecycle and dispatch ports. |
| `StangaNetLib.Core.Specifications` | `ISpecification<T>`, `BaseSpecification<T>` | Encapsulated query logic and domain specifications. |
| `StangaNetLib.Core.Repositories` | `IRepository<T, TId>` | Persistence ports for aggregates/entities. |
| `StangaNetLib.Core.ValueObjects` | `ValueObject` | Structural equality primitives for domain values. |
| `StangaNetLib.Core.Guards` | `Guard.Against` | Defensive programming and assertion utilities. |
| `StangaNetLib.Core.Pagination` | `PaginationParams`, `PagedResult<T>` | Standardized pagination and paging results. |
| `StangaNetLib.Core.Validators` | `ValidationResult`, `SettingsValidatorBase<TOptions>` | Domain validation and options validation base. |
| `StangaNetLib.Core.Exceptions` | `DomainException` | Base exceptions for domain-specific errors. |
| `StangaNetLib.Core.Auditing` | `IAuditService`, `AuditEntry` | Audit logging ports and entry model. |

### Error details

`ErrorDetails.WithDetails` attaches JSON-serializable details to an `Error` instance, so domain and application code can report the limit a rule broke without referencing ASP.NET Core. HTTP integrations such as [`StangaNetLib.AspNetCore`](https://github.com/StangaNet/StangaNetLib.AspNetCore) render them as `details`.

```csharp
return Result.Failure(Error.Validation("File", "The file is too large.")
    .WithDetails(new Dictionary<string, object?> { ["maxSizeBytes"] = maxBytes }));
```

Details are bound to the instance (reference identity): an equal `Error` built elsewhere, or a `with` copy, has none. Never put secrets or third-party personal data in them.

---

## Project Structure

```
StangaNetLib.Core/
├── assets/
│   └── package-icon.png
├── build/
│   └── StangaNetLib.Core.props  # MSBuild auto-import — injects AssemblyMetadata into consumers
├── src/
│   └── StangaNetLib.Core/
│       ├── Auditing/          # IAuditService, AuditEntry
│       ├── Common/            # Entity, AggregateRoot, Result, Error, ErrorType, IUnitOfWork
│       ├── Events/            # DomainEvent, IDomainEventDispatcher, IDomainEventHandler
│       ├── Exceptions/        # DomainException
│       ├── Guards/            # Guard.Against
│       ├── Pagination/        # PaginationParams, PagedResult
│       ├── Repositories/      # IRepository
│       ├── Specifications/    # ISpecification, BaseSpecification
│       ├── Validators/        # ValidationResult, SettingsValidatorBase
│       └── ValueObjects/      # ValueObject
└── tests/
    └── StangaNetLib.Core.Tests/
```
