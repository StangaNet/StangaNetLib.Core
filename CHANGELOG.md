# Changelog

All notable changes to **StangaNetLib.Core** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]


## [2.1.0] - 2026-12-22

### Added
- `ErrorDetails.WithDetails` / `TryGetDetails`: structured, JSON-serializable details bound to an `Error` instance, rendered as `details` by HTTP integrations such as StangaNetLib.AspNetCore.

## [2.0.0] - 2026-12-18

### Removed
- **Breaking:** drop the `net8.0` and `net9.0` target frameworks — .NET 8 and .NET 9 reached end of support on 2026-11-10. Projects on .NET 8/9 can keep using 1.0.1; the 1.x line is deprecated and receives no further updates.

### Changed
- Target `net10.0` and `net11.0`; build with .NET SDK 11. No public API changes.
- Update dependencies: `Microsoft.Extensions.Options` 8.0.2 → 10.0.16.
- Update test dependencies.

## [1.0.1] - 2026-10-23

### Changed
- Add `net10.0` target framework alongside `net8.0` and `net9.0`.
- Require .NET SDK 10 (global.json) to multi-target `net8.0` / `net9.0` / `net10.0`; opt in Microsoft.Testing.Platform as the `dotnet test` runner.

## [1.0.0] - 2026-10-16

### Added
- Clean Architecture / DDD foundation: `Entity`, `AggregateRoot`, `Result` / `Error`, value objects.
- Specifications (`ISpecification`, `BaseSpecification`, And/Or/Not), guards, pagination.
- Validators (`ValidationResult`, `SettingsValidatorBase`), `DomainException`.
- Ports for repositories, unit of work, domain events, and auditing (`AuditEntry`, `IAuditService`).
- Dual targeting `net8.0` / `net9.0`, XML docs, symbols (`snupkg`), package icon, and MSBuild consumer metadata stamp.
- CI via shared StangaNet reusable workflow (push / PR / manual; publish outside PRs).

[Unreleased]: https://github.com/StangaNet/StangaNetLib.Core/compare/v2.1.0...HEAD
[2.1.0]: https://github.com/StangaNet/StangaNetLib.Core/compare/v2.0.0...v2.1.0
[2.0.0]: https://github.com/StangaNet/StangaNetLib.Core/compare/v1.0.1...v2.0.0
[1.0.1]: https://github.com/StangaNet/StangaNetLib.Core/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/StangaNet/StangaNetLib.Core/releases/tag/v1.0.0
