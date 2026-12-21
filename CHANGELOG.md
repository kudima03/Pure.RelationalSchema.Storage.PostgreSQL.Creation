# Changelog

All notable changes to `Pure.RelationalSchema.Storage.PostgreSQL.Creation` are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0-preview.2.0.0] - 2026-12-21

### Changed

- **Breaking:** updated `Pure.RelationalSchema.HashCodes` to 4.0.0, which uses `Pure.HashCodes` 3.0.0. Every hash value changes, so the PostgreSQL name of every schema, table, column, index and foreign key changes as well: objects created by an earlier version are not found under the new names. Persisted hashes must be recomputed; existing databases are renamed by the one-time rename of Pure.RelationalSchema.Storage.PostgreSQL.Migration (kudima03/Pure.RelationalSchema.Storage.PostgreSQL.Migration#31).
- **Breaking:** `PostgreSqlCreatedSchema.Equals` now throws `NotSupportedException`, and so do `GetHashCode` and `ToString`, as in Pure.Primitives. Before, `Equals` returned `true` for the same instance and `false` for `null`, `GetHashCode` threw only through a field, and `ToString` ran the DDL. This also affects `==` and `!=` between two different instances and APIs that call `Equals` internally, such as `List<T>.Contains`.
- Bump `Pure.Primitives` from 3.8.0 to 4.1.0.
- Bump `Pure.Primitives.Choices` from 1.4.0 to 2.0.0.
- Bump `Pure.Primitives.String.Operations` from 1.8.0 to 2.0.0.
- Bump `Pure.Primitives.Switches` from 2.0.0 to 3.0.0.
- Bump `Pure.RelationalSchema` from 2.2.0 to 3.0.0.
- Bump `Pure.RelationalSchema.HashCodes` from 3.4.0 to 4.0.0.

### Fixed

- Two indexes over the same columns in a different order are both created (#33). Before, they got the same name, and `CREATE INDEX IF NOT EXISTS` silently skipped the second one.
- Calling `ToString` on a `PostgreSqlCreatedSchema`, or inspecting one in the debugger, no longer creates the schema.

## [0.1.0-preview.1.0.0] - 2026-11-11

### Added

- Add the `net11.0` target framework.

### Changed

- Run tests and CI on .NET 11; the build workflow installs only the .NET 11 SDK.
- Bump `Pure.Primitives` from 3.7.0 to 3.8.0.
- Bump `Pure.Primitives.Abstractions` from 4.3.0 to 4.4.0.
- Bump `Pure.Primitives.Choices` from 1.3.0 to 1.4.0.
- Bump `Pure.Primitives.String.Operations` from 1.7.0 to 1.8.0.
- Bump `Pure.Primitives.Switches` from 1.2.0 to 2.0.0.
- Bump `Pure.RelationalSchema` from 2.1.0 to 2.2.0.
- Bump `Pure.RelationalSchema.HashCodes` from 3.3.0 to 3.4.0.

## [0.1.0-preview.0.4.0] - 2026-10-23

### Changed

- Bump `Pure.Primitives.String.Operations` from 1.6.0 to 1.7.0.

## [0.1.0-preview.0.3.1] - 2026-10-22

### Fixed

- Reject foreign keys whose referencing or referenced table is not part of the schema: `PostgreSqlCreatedSchema` now throws an `ArgumentException` while building the creation script, before any SQL is executed, instead of failing only once the generated DDL reached PostgreSQL. Cross-schema foreign keys are not supported.

## [0.1.0-preview.0.3.0] - 2026-10-22

### Changed

- Bump `Pure.Primitives.Choices` from 1.2.2 to 1.3.0.
- Bump `Pure.Primitives.String.Operations` from 1.5.1 to 1.6.0.
- Bump `Pure.Primitives.Switches` from 1.1.3 to 1.2.0.
- Bump `Pure.RelationalSchema` from 2.0.3 to 2.1.0.

## [0.1.0-preview.0.2.0] - 2026-10-22

### Changed

- Bump `Pure.Primitives` from 3.6.5 to 3.7.0.
- Mark the package as AOT compatible (`IsAotCompatible` set to `true`); the AOT, trim and single-file analyzers now run on every target framework.

## [0.1.0-preview.0.1.0] - 2026-10-15

### Added

- Initial release: schema creation (`PostgreSqlCreatedSchema` and DDL statement builders) extracted from `Pure.RelationalSchema.Storage.PostgreSQL` 0.1.0-preview.8.1.2 without behavioural changes. See the [source package's CHANGELOG](https://github.com/kudima03/Pure.RelationalSchema.Storage.PostgreSQL/blob/main/CHANGELOG.md) for earlier history.
