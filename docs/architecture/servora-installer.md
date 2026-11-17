<!-- copit:generated:start – dieser Block wird von Copit neu erzeugt -->
# Servora.Installer

[← Architektur](README.md) · Pfad [`src/Servora.Installer`](../../src/Servora.Installer) · csproj · C# · 60 Dateien · 4 181 Zeilen

## Abhängigkeiten

- **genutzt von:** [Servora.Tests.Unit](servora-tests-unit.md)
- **Pakete:** `System.ServiceProcess.ServiceController`

**Namespaces:** `Servora.Installer.Abstractions`, `Servora.Installer.Cli`, `Servora.Installer.Core`, `Servora.Installer.Model`, `Servora.Installer.Payload`, `Servora.Installer.Platform`

## Dateien

| Datei | Typen / Exporte | Zeilen |
|---|---|---|
| [`Abstractions/IEventLogRegistrar.cs`](../../src/Servora.Installer/Abstractions/IEventLogRegistrar.cs) | `IEventLogRegistrar` | 18 |
| [`Abstractions/IFileSystem.cs`](../../src/Servora.Installer/Abstractions/IFileSystem.cs) | `IFileSystem` | 58 |
| [`Abstractions/IHealthProbe.cs`](../../src/Servora.Installer/Abstractions/IHealthProbe.cs) | `IHealthProbe` | 14 |
| [`Abstractions/IInstallerEnvironment.cs`](../../src/Servora.Installer/Abstractions/IInstallerEnvironment.cs) | `IInstallerEnvironment` | 32 |
| [`Abstractions/IInstallerUi.cs`](../../src/Servora.Installer/Abstractions/IInstallerUi.cs) | `IInstallerUi` | 71 |
| [`Abstractions/IPayloadSource.cs`](../../src/Servora.Installer/Abstractions/IPayloadSource.cs) | `IPayloadSource` | 13 |
| [`Abstractions/IPortChecker.cs`](../../src/Servora.Installer/Abstractions/IPortChecker.cs) | `IPortChecker` | 11 |
| [`Abstractions/IProcessRunner.cs`](../../src/Servora.Installer/Abstractions/IProcessRunner.cs) | `IProcessRunner` | 21 |
| [`Abstractions/IServiceManager.cs`](../../src/Servora.Installer/Abstractions/IServiceManager.cs) | `IServiceManager` | 49 |
| [`Cli/CommandLineParser.cs`](../../src/Servora.Installer/Cli/CommandLineParser.cs) | `CommandLineParser` | 251 |
| [`Cli/CommandLineParseResult.cs`](../../src/Servora.Installer/Cli/CommandLineParseResult.cs) | `CommandLineParseResult` | 11 |
| [`Cli/HelpText.cs`](../../src/Servora.Installer/Cli/HelpText.cs) | `HelpText` | 49 |
| [`Cli/InstallerCommand.cs`](../../src/Servora.Installer/Cli/InstallerCommand.cs) | `InstallerCommand` | 27 |
| [`Cli/InstallerOptions.cs`](../../src/Servora.Installer/Cli/InstallerOptions.cs) | `InstallerOptions` | 53 |
| [`Core/AccessControlManager.cs`](../../src/Servora.Installer/Core/AccessControlManager.cs) | `AccessControlManager` | 93 |
| [`Core/BackupManager.cs`](../../src/Servora.Installer/Core/BackupManager.cs) | `BackupManager` | 92 |
| [`Core/FileTreeCopier.cs`](../../src/Servora.Installer/Core/FileTreeCopier.cs) | `FileTreeCopier` | 110 |
| [`Core/FirewallManager.cs`](../../src/Servora.Installer/Core/FirewallManager.cs) | `FirewallManager` | 58 |
| [`Core/HealthMonitor.cs`](../../src/Servora.Installer/Core/HealthMonitor.cs) | `HealthMonitor` | 58 |
| [`Core/HealthUrlResolver.cs`](../../src/Servora.Installer/Core/HealthUrlResolver.cs) | `HealthUrlResolver` | 74 |
| [`Core/InstallerApp.cs`](../../src/Servora.Installer/Core/InstallerApp.cs) | `InstallerApp` | 141 |
| [`Core/InstallerContext.cs`](../../src/Servora.Installer/Core/InstallerContext.cs) | `InstallerContext` | 139 |
| [`Core/InstallWorkflow.cs`](../../src/Servora.Installer/Core/InstallWorkflow.cs) | `InstallWorkflow` | 314 |
| [`Core/InstanceSettingsFile.cs`](../../src/Servora.Installer/Core/InstanceSettingsFile.cs) | `InstanceSettingsFile` | 133 |
| [`Core/InteractiveMenu.cs`](../../src/Servora.Installer/Core/InteractiveMenu.cs) | `InteractiveMenu` | 68 |
| [`Core/LayoutResolver.cs`](../../src/Servora.Installer/Core/LayoutResolver.cs) | `LayoutResolver` | 136 |
| [`Core/PayloadStager.cs`](../../src/Servora.Installer/Core/PayloadStager.cs) | `PayloadStager` | 66 |
| [`Core/ProductVersion.cs`](../../src/Servora.Installer/Core/ProductVersion.cs) | `ProductVersion` | 90 |
| [`Core/ScCommandBuilder.cs`](../../src/Servora.Installer/Core/ScCommandBuilder.cs) | `ScCommandBuilder` | 65 |
| [`Core/StatusReporter.cs`](../../src/Servora.Installer/Core/StatusReporter.cs) | `StatusReporter` | 89 |
| [`Core/UninstallWorkflow.cs`](../../src/Servora.Installer/Core/UninstallWorkflow.cs) | `UninstallWorkflow` | 142 |
| [`Core/UpdateWorkflow.cs`](../../src/Servora.Installer/Core/UpdateWorkflow.cs) | `UpdateWorkflow` | 241 |
| [`Model/ExitCode.cs`](../../src/Servora.Installer/Model/ExitCode.cs) | `ExitCode` | 33 |
| [`Model/HealthCheckOutcome.cs`](../../src/Servora.Installer/Model/HealthCheckOutcome.cs) | `HealthCheckOutcome` | 15 |
| [`Model/HealthProbeResult.cs`](../../src/Servora.Installer/Model/HealthProbeResult.cs) | `HealthProbeResult` | 15 |
| [`Model/InstallerException.cs`](../../src/Servora.Installer/Model/InstallerException.cs) | `InstallerException` | 30 |
| [`Model/InstallerLayout.cs`](../../src/Servora.Installer/Model/InstallerLayout.cs) | `InstallerLayout` | 15 |
| [`Model/InstallerTimings.cs`](../../src/Servora.Installer/Model/InstallerTimings.cs) | `InstallerTimings` | 24 |
| [`Model/MessageTone.cs`](../../src/Servora.Installer/Model/MessageTone.cs) | `MessageTone` | 24 |
| [`Model/ProcessResult.cs`](../../src/Servora.Installer/Model/ProcessResult.cs) | `ProcessResult` | 11 |
| [`Model/ProductInfo.cs`](../../src/Servora.Installer/Model/ProductInfo.cs) | `ProductInfo` | 61 |
| [`Model/ServiceAccountKind.cs`](../../src/Servora.Installer/Model/ServiceAccountKind.cs) | `ServiceAccountKind` | 18 |
| [`Model/ServiceDefinition.cs`](../../src/Servora.Installer/Model/ServiceDefinition.cs) | `ServiceDefinition` | 17 |
| [`Model/ServiceInfo.cs`](../../src/Servora.Installer/Model/ServiceInfo.cs) | `ServiceInfo` | 19 |
| [`Model/ServiceState.cs`](../../src/Servora.Installer/Model/ServiceState.cs) | `ServiceState` | 33 |
| [`Model/StagedPayload.cs`](../../src/Servora.Installer/Model/StagedPayload.cs) | `StagedPayload` | 8 |
| [`Payload/DirectoryPayloadSource.cs`](../../src/Servora.Installer/Payload/DirectoryPayloadSource.cs) | `DirectoryPayloadSource` | 33 |
| [`Payload/EmbeddedPayloadSource.cs`](../../src/Servora.Installer/Payload/EmbeddedPayloadSource.cs) | `EmbeddedPayloadSource` | 34 |
| [`Payload/PayloadLocator.cs`](../../src/Servora.Installer/Payload/PayloadLocator.cs) | `PayloadLocator` | 47 |
| [`Payload/ZipFilePayloadSource.cs`](../../src/Servora.Installer/Payload/ZipFilePayloadSource.cs) | `ZipFilePayloadSource` | 17 |
| [`Platform/ConsoleUi.cs`](../../src/Servora.Installer/Platform/ConsoleUi.cs) | `ConsoleUi` | 244 |
| [`Platform/ElevatedRelauncher.cs`](../../src/Servora.Installer/Platform/ElevatedRelauncher.cs) | `ElevatedRelauncher` | 51 |
| [`Platform/HttpHealthProbe.cs`](../../src/Servora.Installer/Platform/HttpHealthProbe.cs) | `HttpHealthProbe` | 35 |
| [`Platform/PhysicalFileSystem.cs`](../../src/Servora.Installer/Platform/PhysicalFileSystem.cs) | `PhysicalFileSystem` | 88 |
| [`Platform/SystemProcessRunner.cs`](../../src/Servora.Installer/Platform/SystemProcessRunner.cs) | `SystemProcessRunner` | 94 |
| [`Platform/TcpPortChecker.cs`](../../src/Servora.Installer/Platform/TcpPortChecker.cs) | `TcpPortChecker` | 29 |
| [`Platform/WindowsEventLogRegistrar.cs`](../../src/Servora.Installer/Platform/WindowsEventLogRegistrar.cs) | `WindowsEventLogRegistrar` | 38 |
| [`Platform/WindowsInstallerEnvironment.cs`](../../src/Servora.Installer/Platform/WindowsInstallerEnvironment.cs) | `WindowsInstallerEnvironment` | 43 |
| [`Platform/WindowsServiceManager.cs`](../../src/Servora.Installer/Platform/WindowsServiceManager.cs) | `WindowsServiceManager` | 222 |
| [`Program.cs`](../../src/Servora.Installer/Program.cs) |  | 96 |

## Änderungen

- 07.11.2026 [`dc53c463`](https://github.com/flattifabi/Servora/commit/dc53c463c79a5a9a8e9b7a25c5ea969489f407aa) T-12: Installer, Windows service and release pipeline – flattinger.fabian
- 07.11.2026 [`52fa7584`](https://github.com/flattifabi/Servora/commit/52fa75845d7ea8079366a108794c4db59f80f2dd) T-12: Installer, Windows service and release pipeline – flattinger.fabian
- 07.11.2026 [`db179d9e`](https://github.com/flattifabi/Servora/commit/db179d9e5f4e2510e0e38c58aa5b56ed0587773b) T-01: Platform kernel, design system, orchestration docs – Servora Orchestrator
- 07.11.2026 [`bf8e6245`](https://github.com/flattifabi/Servora/commit/bf8e62458b92287bea046e32f6cb9aa83eb77928) T-01: Platform kernel, design system, orchestration docs – Servora Orchestrator
<!-- copit:generated:end -->

## Zweck

_Wofür ist dieses Modul da? – wird vom Doku-Agent ergänzt oder von Hand gepflegt._

## Wichtige Abläufe

_–_
