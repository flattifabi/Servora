<div align="center">

<img src="site/favicon.svg" width="84" height="84" alt="Servora logo">

# Servora

**The service desk that runs on your own server.**

Incidents, requests, changes, knowledge and assets in one web app.<br>
Free, open source, and installed on Windows with a single download.

[![Release](https://img.shields.io/github/v/release/flattifabi/Servora?include_prereleases&label=release&color=1b4535)](https://github.com/flattifabi/Servora/releases)
[![CI](https://github.com/flattifabi/Servora/actions/workflows/ci.yml/badge.svg)](https://github.com/flattifabi/Servora/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-1b4535)](LICENSE)

[Website](https://flattifabi.github.io/Servora/) · [Download](https://github.com/flattifabi/Servora/releases) · [Install](#install) · [Documentation](#documentation)

<img src="site/img/my-work-forest.webp" alt="Servora agent workspace with open incidents, priorities and recent activity">

</div>

> [!NOTE]
> Servora is a beta (0.x). Use it on your internal network for now, not on the open internet.

## What you get

| | |
|---|---|
| **Service management** | Incidents, problems, changes with CAB approval, requests, a service catalog, approvals and SLAs |
| **Self-service portal** | Employees order services, report issues, search articles and follow their own requests |
| **Knowledge** | Articles with drafts, review, versions and feedback |
| **CMDB and assets** | Configuration items with your own classes, a dependency map and the asset lifecycle |
| **Automation** | Flow Designer, schedules, webhooks, REST data sources with an allow list, import sets |
| **Platform studio** | Your own tables and fields, business rules, SLA definitions and notifications, without code |
| **Identity** | Local accounts, LDAP and Active Directory, Windows single sign-on, permissions by role and group |
| **API and AI** | REST API with scoped keys, an MCP server, and an assistant for Claude, OpenAI, Azure OpenAI or a local model |
| **Operations** | Backup and restore, live logs, a tamper-evident audit log, health checks, dashboards and reports |

<table>
  <tr>
    <td width="50%"><img src="site/img/portal-forest.webp" alt="Employee portal with search and service categories"></td>
    <td width="50%"><img src="site/img/portal-ocean.webp" alt="The same portal in a blue brand colour"></td>
  </tr>
  <tr>
    <td>The employee portal</td>
    <td>The same portal after changing one accent colour</td>
  </tr>
</table>

## Install

**You need** Windows Server 2016 or later, or Windows 10/11 (64-bit), administrator rights, about 400 MB of disk space and
one free port. .NET is included. SQLite is built in; SQL Server and PostgreSQL are optional.

1. **Download** `ServoraSetup-<version>-win-x64.exe` from the [releases](https://github.com/flattifabi/Servora/releases).
2. **Run it as administrator** and choose **Install**. Confirm the folder, the port (5080) and the firewall rule.
   Servora now runs as a Windows service.
3. **Finish the setup wizard** that opens at `http://localhost:5080/setup`. Pick the database, then set your company name
   and accent colour. Switch on **Install sample data** if you only want to look around.
4. **Sign in** with `admin` / `admin`. Servora asks for a new password straight away.

<details>
<summary><b>Windows shows a warning when I start the installer</b></summary>

The installer is not code-signed yet. Compare its checksum with `SHA256SUMS.txt` from the same release:

```powershell
Get-FileHash -Algorithm SHA256 .\ServoraSetup-<version>-win-x64.exe
```

If the values match, choose **More info** and then **Run anyway**.

</details>

<details>
<summary><b>Install without prompts</b></summary>

Run this in an elevated PowerShell:

```powershell
# Defaults: port 5080, no firewall rule
.\ServoraSetup-<version>-win-x64.exe install --silent

# Other port and folder, open the firewall
.\ServoraSetup-<version>-win-x64.exe install --silent --port 8080 --install-dir "D:\Servora" --firewall
```

All options and exit codes are in the [installation guide](docs/operations/installation.md#command-reference).

</details>

## First steps after signing in

| Step | Where |
|---|---|
| Set your logo, name, colour and mail server | **Administration → System Settings** |
| Connect Active Directory, or create users and groups | **Administration → Directory & SSO**, **Users**, **Groups** |
| Build the services employees can order | **Service Management → Service Catalog** |
| Define response and resolution times | **Platform Studio → SLA Definitions** |
| Schedule backups | **Operations → Backup & Restore** |
| Connect an AI provider (optional) | **Administration → AI & Agents** |

To remove the sample data later, open **Backup & Restore → Reset data**. It creates a backup first and keeps your settings.

## Update

Run the installer of the new version and choose **Update**, or use `update --silent`. It backs up the program files, checks
that the new version starts, and goes back to the old one if it does not. Your data stays in place, and the database is
backed up before its schema changes. Details are in the [upgrade guide](docs/operations/upgrade.md).

## Run it from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/flattifabi/Servora.git
cd Servora
dotnet run --project src/Servora.Web
```

Open http://localhost:5080 and sign in with `admin` / `admin`. The SQLite database is in `src/Servora.Web/App_Data`.
Set the environment variable `Servora__SeedDemoData=true` before the start to add sample data.

```bash
dotnet test Servora.slnx
```

<details>
<summary><b>Repository layout</b></summary>

```
src/
  Servora.Domain/          Entities and domain rules
  Servora.Application/     Use cases, services and contracts
  Servora.Infrastructure/  EF Core, LDAP/AD, SMTP, HTTP, encryption, background services
  Servora.Persistence.*/   SQLite, SQL Server and PostgreSQL with their migrations
  Servora.Web/             Blazor UI, REST API, MCP endpoint, Windows service host
  Servora.Installer/       Installer and updater
tests/                     Unit tests
docs/                      Operations, modules, architecture, development
site/                      Homepage (GitHub Pages)
```

</details>

## Documentation

| Run it | Use it | Develop it |
|---|---|---|
| [Installation](docs/operations/installation.md) | [Incidents, problems, SLAs](docs/modules/itsm.md) | [Architecture](docs/architecture/overview.md) |
| [Configuration and HTTPS](docs/operations/configuration.md) | [Changes, catalog, requests](docs/modules/service-management.md) | [Database migrations](docs/development/migrations.md) |
| [Upgrade and rollback](docs/operations/upgrade.md) | [Portal](docs/modules/portal.md) | [UI guidelines](docs/development/ui-guidelines.md) |
| [Backup and restore](docs/operations/backup-restore.md) | [Automation and integration](docs/modules/automation-integration.md) | [API, MCP and AI](docs/modules/api-mcp-ai.md) |
| [Troubleshooting](docs/operations/troubleshooting.md) | [Users, groups, directory](docs/modules/identity.md) | [Changelog](CHANGELOG.md) |

Found a bug or missing something? [Open an issue](https://github.com/flattifabi/Servora/issues).

## License

[MIT](LICENSE), free for commercial and private use.
