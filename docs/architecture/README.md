<!-- copit:generated:start – dieser Block wird von Copit neu erzeugt -->
# Code & Architektur

[← Doku-Start](../README.md) · [Verlauf](../history/README.md) · [Projektwissen](../knowledge/README.md)

## Module

| Modul | Pfad | Sprache | Dateien | Zeilen | nutzt |
|---|---|---|---|---|---|
| [Servora.Application](servora-application.md) | [`src/Servora.Application`](../../src/Servora.Application) | C# | 788 | 56 515 | Servora.Domain |
| [Servora.Domain](servora-domain.md) | [`src/Servora.Domain`](../../src/Servora.Domain) | C# | 160 | 5 429 |  |
| [Servora.Infrastructure](servora-infrastructure.md) | [`src/Servora.Infrastructure`](../../src/Servora.Infrastructure) | C# | 272 | 19 159 | Servora.Application |
| [Servora.Installer](servora-installer.md) | [`src/Servora.Installer`](../../src/Servora.Installer) | C# | 60 | 4 181 |  |
| [Servora.Persistence.PostgreSql](servora-persistence-postgresql.md) | [`src/Servora.Persistence.PostgreSql`](../../src/Servora.Persistence.PostgreSql) | C# | 7 | 19 672 | Servora.Infrastructure |
| [Servora.Persistence.Sqlite](servora-persistence-sqlite.md) | [`src/Servora.Persistence.Sqlite`](../../src/Servora.Persistence.Sqlite) | C# | 7 | 19 654 | Servora.Infrastructure |
| [Servora.Persistence.SqlServer](servora-persistence-sqlserver.md) | [`src/Servora.Persistence.SqlServer`](../../src/Servora.Persistence.SqlServer) | C# | 7 | 19 676 | Servora.Infrastructure |
| [Servora.Web](servora-web.md) | [`src/Servora.Web`](../../src/Servora.Web) | C# | 114 | 5 770 | Servora.Infrastructure, Servora.Persistence.Sqlite, Servora.Persistence.SqlServer, Servora.Persistence.PostgreSql |
| [Servora.Tests.Unit](servora-tests-unit.md) | [`tests/Servora.Tests.Unit`](../../tests/Servora.Tests.Unit) | C# | 247 | 20 870 | Servora.Domain, Servora.Application, Servora.Infrastructure, Servora.Persistence.Sqlite, Servora.Persistence.SqlServer, Servora.Persistence.PostgreSql, Servora.Installer, Servora.Web |

## Abhängigkeiten

```mermaid
graph LR
  servora_web["Servora.Web"]
  servora_domain["Servora.Domain"]
  servora_installer["Servora.Installer"]
  servora_application["Servora.Application"]
  servora_tests_unit["Servora.Tests.Unit"]
  servora_infrastructure["Servora.Infrastructure"]
  servora_persistence_sqlite["Servora.Persistence.Sqlite"]
  servora_persistence_sqlserver["Servora.Persistence.SqlServer"]
  servora_persistence_postgresql["Servora.Persistence.PostgreSql"]
  servora_web --> servora_infrastructure
  servora_web --> servora_persistence_sqlite
  servora_web --> servora_persistence_sqlserver
  servora_web --> servora_persistence_postgresql
  servora_application --> servora_domain
  servora_tests_unit --> servora_domain
  servora_tests_unit --> servora_application
  servora_tests_unit --> servora_infrastructure
  servora_tests_unit --> servora_persistence_sqlite
  servora_tests_unit --> servora_persistence_sqlserver
  servora_tests_unit --> servora_persistence_postgresql
  servora_tests_unit --> servora_installer
  servora_tests_unit --> servora_web
  servora_infrastructure --> servora_application
  servora_persistence_sqlite --> servora_infrastructure
  servora_persistence_sqlserver --> servora_infrastructure
  servora_persistence_postgresql --> servora_infrastructure
```
<!-- copit:generated:end -->

## Überblick

_Architektur-Überblick – wird vom Doku-Agent ergänzt oder von Hand gepflegt._
