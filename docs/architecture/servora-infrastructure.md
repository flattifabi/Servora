<!-- copit:generated:start – dieser Block wird von Copit neu erzeugt -->
# Servora.Infrastructure

[← Architektur](README.md) · Pfad [`src/Servora.Infrastructure`](../../src/Servora.Infrastructure) · csproj · C# · 272 Dateien · 19 159 Zeilen

## Abhängigkeiten

- **nutzt:** [Servora.Application](servora-application.md)
- **genutzt von:** [Servora.Web](servora-web.md), [Servora.Tests.Unit](servora-tests-unit.md), [Servora.Persistence.Sqlite](servora-persistence-sqlite.md), [Servora.Persistence.SqlServer](servora-persistence-sqlserver.md), [Servora.Persistence.PostgreSql](servora-persistence-postgresql.md)
- **Pakete:** `Microsoft.EntityFrameworkCore.Relational`, `System.DirectoryServices.Protocols`

**Namespaces:** `Servora.Infrastructure.Activity`, `Servora.Infrastructure.Ai`, `Servora.Infrastructure.Analytics`, `Servora.Infrastructure.Api`, `Servora.Infrastructure.Assets`, `Servora.Infrastructure.Automation`, `Servora.Infrastructure.Backup`, `Servora.Infrastructure.Catalog`, `Servora.Infrastructure.Changes`, `Servora.Infrastructure.Cmdb`, `Servora.Infrastructure.Common`, `Servora.Infrastructure.Configuration`, `Servora.Infrastructure.Events`, `Servora.Infrastructure.Hosting`, `Servora.Infrastructure.Identity`, `Servora.Infrastructure.Integration`, `Servora.Infrastructure.Itsm`, `Servora.Infrastructure.Knowledge`, `Servora.Infrastructure.Modules`, `Servora.Infrastructure.Observability`

## Dateien

| Datei | Typen / Exporte | Zeilen |
|---|---|---|
| [`Activity/AttachmentService.cs`](../../src/Servora.Infrastructure/Activity/AttachmentService.cs) | `AttachmentService` | 128 |
| [`Ai/AiHttpTransport.cs`](../../src/Servora.Infrastructure/Ai/AiHttpTransport.cs) | `AiHttpTransport` | 110 |
| [`Ai/AnthropicClient.cs`](../../src/Servora.Infrastructure/Ai/AnthropicClient.cs) | `AnthropicClient` | 49 |
| [`Ai/AnthropicWireFormat.cs`](../../src/Servora.Infrastructure/Ai/AnthropicWireFormat.cs) | `AnthropicWireFormat` | 122 |
| [`Ai/AzureOpenAiClient.cs`](../../src/Servora.Infrastructure/Ai/AzureOpenAiClient.cs) | `AzureOpenAiClient` | 52 |
| [`Ai/OpenAiCompatibleClient.cs`](../../src/Servora.Infrastructure/Ai/OpenAiCompatibleClient.cs) | `OpenAiCompatibleClient` | 47 |
| [`Ai/OpenAiWireFormat.cs`](../../src/Servora.Infrastructure/Ai/OpenAiWireFormat.cs) | `OpenAiWireFormat` | 125 |
| [`Analytics/AnalyticsSeeder.cs`](../../src/Servora.Infrastructure/Analytics/AnalyticsSeeder.cs) | `AnalyticsSeeder` | 96 |
| [`Api/ApiUsageMaintenanceService.cs`](../../src/Servora.Infrastructure/Api/ApiUsageMaintenanceService.cs) | `ApiUsageMaintenanceService` | 91 |
| [`Assets/AssetSeeder.cs`](../../src/Servora.Infrastructure/Assets/AssetSeeder.cs) | `AssetSeeder` | 100 |
| [`Automation/AutomationSeeder.cs`](../../src/Servora.Infrastructure/Automation/AutomationSeeder.cs) | `AutomationSeeder` | 177 |
| [`Automation/FlowEngineWorker.cs`](../../src/Servora.Infrastructure/Automation/FlowEngineWorker.cs) | `FlowEngineWorker` | 154 |
| [`Automation/FlowRunQueue.cs`](../../src/Servora.Infrastructure/Automation/FlowRunQueue.cs) | `FlowRunQueue` | 82 |
| [`Automation/SchedulerWorker.cs`](../../src/Servora.Infrastructure/Automation/SchedulerWorker.cs) | `SchedulerWorker` | 72 |
| [`Backup/AesGcmChunkReadStream.cs`](../../src/Servora.Infrastructure/Backup/AesGcmChunkReadStream.cs) | `AesGcmChunkReadStream` | 209 |
| [`Backup/AesGcmChunkWriteStream.cs`](../../src/Servora.Infrastructure/Backup/AesGcmChunkWriteStream.cs) | `AesGcmChunkWriteStream` | 143 |
| [`Backup/BackupArchiveFormat.cs`](../../src/Servora.Infrastructure/Backup/BackupArchiveFormat.cs) | `BackupArchiveFormat` | 55 |
| [`Backup/BackupArchiveReader.cs`](../../src/Servora.Infrastructure/Backup/BackupArchiveReader.cs) | `BackupArchiveReader` | 240 |
| [`Backup/BackupArchiveWriter.cs`](../../src/Servora.Infrastructure/Backup/BackupArchiveWriter.cs) | `BackupArchiveWriter` | 121 |
| [`Backup/BackupAuditFlusher.cs`](../../src/Servora.Infrastructure/Backup/BackupAuditFlusher.cs) | `BackupAuditFlusher` | 45 |
| [`Backup/BackupCatalog.cs`](../../src/Servora.Infrastructure/Backup/BackupCatalog.cs) | `BackupCatalog` | 141 |
| [`Backup/BackupCatalogEntry.cs`](../../src/Servora.Infrastructure/Backup/BackupCatalogEntry.cs) | `BackupCatalogEntry` | 48 |
| [`Backup/BackupCipher.cs`](../../src/Servora.Infrastructure/Backup/BackupCipher.cs) | `BackupCipher` | 176 |
| [`Backup/BackupColumnManifest.cs`](../../src/Servora.Infrastructure/Backup/BackupColumnManifest.cs) | `BackupColumnManifest` | 23 |
| [`Backup/BackupCommandLine.cs`](../../src/Servora.Infrastructure/Backup/BackupCommandLine.cs) | `BackupCommandLine` | 389 |
| [`Backup/BackupCommandLineOptions.cs`](../../src/Servora.Infrastructure/Backup/BackupCommandLineOptions.cs) | `BackupCommandLineOptions` | 30 |
| [`Backup/BackupCreateOptions.cs`](../../src/Servora.Infrastructure/Backup/BackupCreateOptions.cs) | `BackupCreateOptions` | 23 |
| [`Backup/BackupEncryptionManifest.cs`](../../src/Servora.Infrastructure/Backup/BackupEncryptionManifest.cs) | `BackupEncryptionManifest` | 24 |
| [`Backup/BackupEngine.cs`](../../src/Servora.Infrastructure/Backup/BackupEngine.cs) | `BackupEngine` | 388 |
| [`Backup/BackupEntryManifest.cs`](../../src/Servora.Infrastructure/Backup/BackupEntryManifest.cs) | `BackupEntryManifest` | 21 |
| [`Backup/BackupException.cs`](../../src/Servora.Infrastructure/Backup/BackupException.cs) | `BackupException` | 21 |
| [`Backup/BackupFileNames.cs`](../../src/Servora.Infrastructure/Backup/BackupFileNames.cs) | `BackupFileNames` | 59 |
| [`Backup/BackupForeignKeyManifest.cs`](../../src/Servora.Infrastructure/Backup/BackupForeignKeyManifest.cs) | `BackupForeignKeyManifest` | 24 |
| [`Backup/BackupIntegrityException.cs`](../../src/Servora.Infrastructure/Backup/BackupIntegrityException.cs) | `BackupIntegrityException` | 21 |
| [`Backup/BackupJobResult.cs`](../../src/Servora.Infrastructure/Backup/BackupJobResult.cs) | `BackupJobResult` | 11 |
| [`Backup/BackupJobRunner.cs`](../../src/Servora.Infrastructure/Backup/BackupJobRunner.cs) | `BackupJobRunner` | 163 |
| [`Backup/BackupJson.cs`](../../src/Servora.Infrastructure/Backup/BackupJson.cs) | `BackupJson` | 17 |
| [`Backup/BackupManifest.cs`](../../src/Servora.Infrastructure/Backup/BackupManifest.cs) | `BackupManifest` | 59 |
| [`Backup/BackupManifestValidator.cs`](../../src/Servora.Infrastructure/Backup/BackupManifestValidator.cs) | `BackupManifestValidator` | 168 |
| [`Backup/BackupOperationLock.cs`](../../src/Servora.Infrastructure/Backup/BackupOperationLock.cs) | `BackupOperationLock` | 67 |
| [`Backup/BackupOperationLockHandle.cs`](../../src/Servora.Infrastructure/Backup/BackupOperationLockHandle.cs) | `BackupOperationLockHandle` | 19 |
| [`Backup/BackupPasswordException.cs`](../../src/Servora.Infrastructure/Backup/BackupPasswordException.cs) | `BackupPasswordException` | 13 |
| [`Backup/BackupRestoreOptions.cs`](../../src/Servora.Infrastructure/Backup/BackupRestoreOptions.cs) | `BackupRestoreOptions` | 15 |
| [`Backup/BackupRestoreResult.cs`](../../src/Servora.Infrastructure/Backup/BackupRestoreResult.cs) | `BackupRestoreResult` | 9 |
| [`Backup/BackupRetentionService.cs`](../../src/Servora.Infrastructure/Backup/BackupRetentionService.cs) | `BackupRetentionService` | 43 |
| [`Backup/BackupRunState.cs`](../../src/Servora.Infrastructure/Backup/BackupRunState.cs) | `BackupRunState` | 35 |
| [`Backup/BackupSchedulerService.cs`](../../src/Servora.Infrastructure/Backup/BackupSchedulerService.cs) | `BackupSchedulerService` | 141 |
| [`Backup/BackupSchemaReader.cs`](../../src/Servora.Infrastructure/Backup/BackupSchemaReader.cs) | `BackupSchemaReader` | 119 |
| [`Backup/BackupSchemaSnapshot.cs`](../../src/Servora.Infrastructure/Backup/BackupSchemaSnapshot.cs) | `BackupSchemaSnapshot` | 8 |
| [`Backup/BackupService.cs`](../../src/Servora.Infrastructure/Backup/BackupService.cs) | `BackupService` | 547 |
| [`Backup/BackupSettingsDocument.cs`](../../src/Servora.Infrastructure/Backup/BackupSettingsDocument.cs) | `BackupSettingsDocument` | 17 |
| [`Backup/BackupSettingsStore.cs`](../../src/Servora.Infrastructure/Backup/BackupSettingsStore.cs) | `BackupSettingsStore` | 139 |
| [`Backup/BackupTableManifest.cs`](../../src/Servora.Infrastructure/Backup/BackupTableManifest.cs) | `BackupTableManifest` | 39 |
| [`Backup/BackupTableOrder.cs`](../../src/Servora.Infrastructure/Backup/BackupTableOrder.cs) | `BackupTableOrder` | 17 |
| [`Backup/BackupTableOrdering.cs`](../../src/Servora.Infrastructure/Backup/BackupTableOrdering.cs) | `BackupTableOrdering` | 99 |
| [`Backup/BackupValueCodec.cs`](../../src/Servora.Infrastructure/Backup/BackupValueCodec.cs) | `BackupValueCodec` | 178 |
| [`Backup/BackupValueType.cs`](../../src/Servora.Infrastructure/Backup/BackupValueType.cs) | `BackupValueType` | 72 |
| [`Backup/DatabaseDumper.cs`](../../src/Servora.Infrastructure/Backup/DatabaseDumper.cs) | `DatabaseDumper` | 67 |
| [`Backup/DatabaseMigrationException.cs`](../../src/Servora.Infrastructure/Backup/DatabaseMigrationException.cs) | `DatabaseMigrationException` | 24 |
| [`Backup/DatabaseMigrationRunner.cs`](../../src/Servora.Infrastructure/Backup/DatabaseMigrationRunner.cs) | `DatabaseMigrationRunner` | 168 |
| [`Backup/DatabaseRestorer.cs`](../../src/Servora.Infrastructure/Backup/DatabaseRestorer.cs) | `DatabaseRestorer` | 262 |
| [`Backup/DataResetCatalog.cs`](../../src/Servora.Infrastructure/Backup/DataResetCatalog.cs) | `DataResetCatalog` | 40 |
| [`Backup/DataResetEngine.cs`](../../src/Servora.Infrastructure/Backup/DataResetEngine.cs) | `DataResetEngine` | 100 |
| [`Backup/DataResetService.cs`](../../src/Servora.Infrastructure/Backup/DataResetService.cs) | `DataResetService` | 94 |
| [`Backup/HashingReadStream.cs`](../../src/Servora.Infrastructure/Backup/HashingReadStream.cs) | `HashingReadStream` | 101 |
| [`Backup/HashingWriteStream.cs`](../../src/Servora.Infrastructure/Backup/HashingWriteStream.cs) | `HashingWriteStream` | 87 |
| [`Backup/HostApplicationRestarter.cs`](../../src/Servora.Infrastructure/Backup/HostApplicationRestarter.cs) | `HostApplicationRestarter` | 37 |
| [`Backup/IBackupDatabase.cs`](../../src/Servora.Infrastructure/Backup/IBackupDatabase.cs) | `IBackupDatabase` | 21 |
| [`Backup/IBackupPasswordSource.cs`](../../src/Servora.Infrastructure/Backup/IBackupPasswordSource.cs) | `IBackupPasswordSource` | 11 |
| [`Backup/OwningStream.cs`](../../src/Servora.Infrastructure/Backup/OwningStream.cs) | `OwningStream` | 65 |
| [`Backup/PendingBackupAudit.cs`](../../src/Servora.Infrastructure/Backup/PendingBackupAudit.cs) | `PendingBackupAudit` | 29 |
| [`Backup/PendingRestoreProcessor.cs`](../../src/Servora.Infrastructure/Backup/PendingRestoreProcessor.cs) | `PendingRestoreProcessor` | 110 |
| [`Backup/PostgreSqlRestoreDialect.cs`](../../src/Servora.Infrastructure/Backup/PostgreSqlRestoreDialect.cs) | `PostgreSqlRestoreDialect` | 74 |
| [`Backup/RestoreDialect.cs`](../../src/Servora.Infrastructure/Backup/RestoreDialect.cs) | `RestoreDialect` | 116 |
| [`Backup/RestoreRequest.cs`](../../src/Servora.Infrastructure/Backup/RestoreRequest.cs) | `RestoreRequest` | 33 |
| [`Backup/RestoreRequestStore.cs`](../../src/Servora.Infrastructure/Backup/RestoreRequestStore.cs) | `RestoreRequestStore` | 99 |
| [`Backup/RestoreTableContext.cs`](../../src/Servora.Infrastructure/Backup/RestoreTableContext.cs) | `RestoreTableContext` | 18 |
| [`Backup/RestoreTicket.cs`](../../src/Servora.Infrastructure/Backup/RestoreTicket.cs) | `RestoreTicket` | 12 |
| [`Backup/SecretStoreBackupPasswordSource.cs`](../../src/Servora.Infrastructure/Backup/SecretStoreBackupPasswordSource.cs) | `SecretStoreBackupPasswordSource` | 20 |
| [`Backup/ServoraBackupDatabase.cs`](../../src/Servora.Infrastructure/Backup/ServoraBackupDatabase.cs) | `ServoraBackupDatabase` | 20 |
| [`Backup/SqliteRestoreDialect.cs`](../../src/Servora.Infrastructure/Backup/SqliteRestoreDialect.cs) | `SqliteRestoreDialect` | 26 |
| [`Backup/SqlServerRestoreDialect.cs`](../../src/Servora.Infrastructure/Backup/SqlServerRestoreDialect.cs) | `SqlServerRestoreDialect` | 66 |
| [`Backup/TableDumpReader.cs`](../../src/Servora.Infrastructure/Backup/TableDumpReader.cs) | `TableDumpReader` | 83 |
| [`Backup/TableDumpWriter.cs`](../../src/Servora.Infrastructure/Backup/TableDumpWriter.cs) | `TableDumpWriter` | 72 |
| [`Catalog/CatalogImageStore.cs`](../../src/Servora.Infrastructure/Catalog/CatalogImageStore.cs) | `CatalogImageStore` | 49 |
| [`Catalog/CatalogSeeder.cs`](../../src/Servora.Infrastructure/Catalog/CatalogSeeder.cs) | `CatalogSeeder` | 363 |
| [`Catalog/CatalogShowcase.cs`](../../src/Servora.Infrastructure/Catalog/CatalogShowcase.cs) | `CatalogShowcase` | 68 |
| [`Catalog/CatalogShowcaseItem.cs`](../../src/Servora.Infrastructure/Catalog/CatalogShowcaseItem.cs) | `CatalogShowcaseItem` | 27 |
| [`Catalog/SeedGroups.cs`](../../src/Servora.Infrastructure/Catalog/SeedGroups.cs) | `SeedGroups` | 11 |
| [`Changes/ChangeManagementSeeder.cs`](../../src/Servora.Infrastructure/Changes/ChangeManagementSeeder.cs) | `ChangeManagementSeeder` | 189 |
| [`Changes/ServiceManagementSeedHelper.cs`](../../src/Servora.Infrastructure/Changes/ServiceManagementSeedHelper.cs) | `ServiceManagementSeedHelper` | 40 |
| [`Cmdb/CmdbReferenceSeeder.cs`](../../src/Servora.Infrastructure/Cmdb/CmdbReferenceSeeder.cs) | `CmdbReferenceSeeder` | 15 |
| [`Cmdb/CmdbSeeder.cs`](../../src/Servora.Infrastructure/Cmdb/CmdbSeeder.cs) | `CmdbSeeder` | 283 |
| [`Common/SystemClock.cs`](../../src/Servora.Infrastructure/Common/SystemClock.cs) | `SystemClock` | 11 |
| [`Configuration/BrandingService.cs`](../../src/Servora.Infrastructure/Configuration/BrandingService.cs) | `BrandingService` | 176 |
| [`Configuration/DatabaseAdminService.cs`](../../src/Servora.Infrastructure/Configuration/DatabaseAdminService.cs) | `DatabaseAdminService` | 148 |
| [`Configuration/EmailConfigurationService.cs`](../../src/Servora.Infrastructure/Configuration/EmailConfigurationService.cs) | `EmailConfigurationService` | 382 |
| [`Configuration/MailOutboxProcessor.cs`](../../src/Servora.Infrastructure/Configuration/MailOutboxProcessor.cs) | `MailOutboxProcessor` | 196 |
| [`Configuration/MailOutboxSignal.cs`](../../src/Servora.Infrastructure/Configuration/MailOutboxSignal.cs) | `MailOutboxSignal` | 33 |
| [`Configuration/OutboundEmailLimits.cs`](../../src/Servora.Infrastructure/Configuration/OutboundEmailLimits.cs) | `OutboundEmailLimits` | 18 |
| [`Configuration/QueuedEmailSender.cs`](../../src/Servora.Infrastructure/Configuration/QueuedEmailSender.cs) | `QueuedEmailSender` | 90 |
| [`Configuration/SetupAccessPolicy.cs`](../../src/Servora.Infrastructure/Configuration/SetupAccessPolicy.cs) | `SetupAccessPolicy` | 42 |
| [`Configuration/SetupService.cs`](../../src/Servora.Infrastructure/Configuration/SetupService.cs) | `SetupService` | 311 |
| [`Configuration/SetupTokenInitializer.cs`](../../src/Servora.Infrastructure/Configuration/SetupTokenInitializer.cs) | `SetupTokenInitializer` | 32 |
| [`Configuration/SetupTokenStore.cs`](../../src/Servora.Infrastructure/Configuration/SetupTokenStore.cs) | `SetupTokenStore` | 101 |
| [`Configuration/SmtpOptionsProvider.cs`](../../src/Servora.Infrastructure/Configuration/SmtpOptionsProvider.cs) | `SmtpOptionsProvider` | 56 |
| [`Configuration/SmtpTransport.cs`](../../src/Servora.Infrastructure/Configuration/SmtpTransport.cs) | `SmtpTransport` | 118 |
| [`Events/RecordEventProcessor.cs`](../../src/Servora.Infrastructure/Events/RecordEventProcessor.cs) | `RecordEventProcessor` | 55 |
| [`Events/RecordEventQueue.cs`](../../src/Servora.Infrastructure/Events/RecordEventQueue.cs) | `RecordEventQueue` | 25 |
| [`Hosting/AppPaths.cs`](../../src/Servora.Infrastructure/Hosting/AppPaths.cs) | `AppPaths` | 48 |
| [`Identity/BuiltInRoleDefinition.cs`](../../src/Servora.Infrastructure/Identity/BuiltInRoleDefinition.cs) | `BuiltInRoleDefinition` | 9 |
| [`Identity/BuiltInRoles.cs`](../../src/Servora.Infrastructure/Identity/BuiltInRoles.cs) | `BuiltInRoles` | 86 |
| [`Identity/DirectorySyncHostedService.cs`](../../src/Servora.Infrastructure/Identity/DirectorySyncHostedService.cs) | `DirectorySyncHostedService` | 84 |
| [`Identity/IdentityDemoSeeder.cs`](../../src/Servora.Infrastructure/Identity/IdentityDemoSeeder.cs) | `IdentityDemoSeeder` | 144 |
| [`Identity/IdentitySeeder.cs`](../../src/Servora.Infrastructure/Identity/IdentitySeeder.cs) | `IdentitySeeder` | 116 |
| [`Identity/LdapCredentialValidator.cs`](../../src/Servora.Infrastructure/Identity/LdapCredentialValidator.cs) | `LdapCredentialValidator` | 90 |
| [`Identity/LdapDirectoryClient.cs`](../../src/Servora.Infrastructure/Identity/LdapDirectoryClient.cs) | `LdapDirectoryClient` | 427 |
| [`Identity/SidFormatter.cs`](../../src/Servora.Infrastructure/Identity/SidFormatter.cs) | `SidFormatter` | 48 |
| [`Identity/SystemScopeProvisioner.cs`](../../src/Servora.Infrastructure/Identity/SystemScopeProvisioner.cs) | `SystemScopeProvisioner` | 38 |
| [`Identity/WindowsSignInService.cs`](../../src/Servora.Infrastructure/Identity/WindowsSignInService.cs) | `WindowsSignInService` | 242 |
| [`Integration/DataSourceAuthHeader.cs`](../../src/Servora.Infrastructure/Integration/DataSourceAuthHeader.cs) | `DataSourceAuthHeader` | 11 |
| [`Integration/DataSourceBlockedException.cs`](../../src/Servora.Infrastructure/Integration/DataSourceBlockedException.cs) | `DataSourceBlockedException` | 6 |
| [`Integration/DataSourceHttp.cs`](../../src/Servora.Infrastructure/Integration/DataSourceHttp.cs) | `DataSourceHttp` | 33 |
| [`Integration/HttpDataSourceInvoker.cs`](../../src/Servora.Infrastructure/Integration/HttpDataSourceInvoker.cs) | `HttpDataSourceInvoker` | 431 |
| [`Integration/IDnsResolver.cs`](../../src/Servora.Infrastructure/Integration/IDnsResolver.cs) | `IDnsResolver` | 14 |
| [`Integration/NetworkAddressPolicy.cs`](../../src/Servora.Infrastructure/Integration/NetworkAddressPolicy.cs) | `NetworkAddressPolicy` | 139 |
| [`Integration/SsrfGuard.cs`](../../src/Servora.Infrastructure/Integration/SsrfGuard.cs) | `SsrfGuard` | 128 |
| [`Integration/SystemDnsResolver.cs`](../../src/Servora.Infrastructure/Integration/SystemDnsResolver.cs) | `SystemDnsResolver` | 22 |
| [`Itsm/ItsmDataSeeder.cs`](../../src/Servora.Infrastructure/Itsm/ItsmDataSeeder.cs) | `ItsmDataSeeder` | 268 |
| [`Itsm/ItsmReferenceSeeder.cs`](../../src/Servora.Infrastructure/Itsm/ItsmReferenceSeeder.cs) | `ItsmReferenceSeeder` | 15 |
| [`Knowledge/KnowledgeSeeder.cs`](../../src/Servora.Infrastructure/Knowledge/KnowledgeSeeder.cs) | `KnowledgeSeeder` | 412 |
| [`Modules/ApiMcpAiModule.cs`](../../src/Servora.Infrastructure/Modules/ApiMcpAiModule.cs) | `ApiMcpAiModule` | 75 |
| [`Modules/AutomationModule.cs`](../../src/Servora.Infrastructure/Modules/AutomationModule.cs) | `AutomationModule` | 84 |
| [`Modules/BackupModule.cs`](../../src/Servora.Infrastructure/Modules/BackupModule.cs) | `BackupModule` | 38 |
| [`Modules/ConfigurationModule.cs`](../../src/Servora.Infrastructure/Modules/ConfigurationModule.cs) | `ConfigurationModule` | 42 |
| [`Modules/CoreModule.cs`](../../src/Servora.Infrastructure/Modules/CoreModule.cs) | `CoreModule` | 86 |
| [`Modules/IdentityModule.cs`](../../src/Servora.Infrastructure/Modules/IdentityModule.cs) | `IdentityModule` | 49 |
| [`Modules/ItsmModule.cs`](../../src/Servora.Infrastructure/Modules/ItsmModule.cs) | `ItsmModule` | 27 |
| [`Modules/KnowledgeCmdbModule.cs`](../../src/Servora.Infrastructure/Modules/KnowledgeCmdbModule.cs) | `KnowledgeCmdbModule` | 40 |
| [`Modules/ObservabilityModule.cs`](../../src/Servora.Infrastructure/Modules/ObservabilityModule.cs) | `ObservabilityModule` | 52 |
| [`Modules/PlatformModule.cs`](../../src/Servora.Infrastructure/Modules/PlatformModule.cs) | `PlatformModule` | 62 |
| [`Modules/PortalModule.cs`](../../src/Servora.Infrastructure/Modules/PortalModule.cs) | `PortalModule` | 30 |
| [`Modules/ServiceManagementModule.cs`](../../src/Servora.Infrastructure/Modules/ServiceManagementModule.cs) | `ServiceManagementModule` | 48 |
| [`Modules/ServoraInfrastructureExtensions.cs`](../../src/Servora.Infrastructure/Modules/ServoraInfrastructureExtensions.cs) | `ServoraInfrastructureExtensions` | 28 |
| [`Observability/AuditService.cs`](../../src/Servora.Infrastructure/Observability/AuditService.cs) | `AuditService` | 92 |
| [`Observability/Health/BackgroundServicesHealthCheck.cs`](../../src/Servora.Infrastructure/Observability/Health/BackgroundServicesHealthCheck.cs) | `BackgroundServicesHealthCheck` | 80 |
| [`Observability/Health/DatabaseHealthCheck.cs`](../../src/Servora.Infrastructure/Observability/Health/DatabaseHealthCheck.cs) | `DatabaseHealthCheck` | 51 |
| [`Observability/Health/DiskSpaceHealthCheck.cs`](../../src/Servora.Infrastructure/Observability/Health/DiskSpaceHealthCheck.cs) | `DiskSpaceHealthCheck` | 68 |
| [`Observability/Health/EventQueueHealthCheck.cs`](../../src/Servora.Infrastructure/Observability/Health/EventQueueHealthCheck.cs) | `EventQueueHealthCheck` | 33 |
| [`Observability/Health/ProcessHealthCheck.cs`](../../src/Servora.Infrastructure/Observability/Health/ProcessHealthCheck.cs) | `ProcessHealthCheck` | 30 |
| [`Observability/Health/SystemHealthService.cs`](../../src/Servora.Infrastructure/Observability/Health/SystemHealthService.cs) | `SystemHealthService` | 88 |
| [`Observability/Logging/InMemoryLogSink.cs`](../../src/Servora.Infrastructure/Observability/Logging/InMemoryLogSink.cs) | `InMemoryLogSink` | 159 |
| [`Observability/Logging/JsonFileLogSink.cs`](../../src/Servora.Infrastructure/Observability/Logging/JsonFileLogSink.cs) | `JsonFileLogSink` | 324 |
| [`Observability/Logging/LogLevelChangeTokenSource.cs`](../../src/Servora.Infrastructure/Observability/Logging/LogLevelChangeTokenSource.cs) | `LogLevelChangeTokenSource` | 20 |
| [`Observability/Logging/LogLevelFilterPostConfigure.cs`](../../src/Servora.Infrastructure/Observability/Logging/LogLevelFilterPostConfigure.cs) | `LogLevelFilterPostConfigure` | 13 |
| [`Observability/Logging/LogLevelSwitch.cs`](../../src/Servora.Infrastructure/Observability/Logging/LogLevelSwitch.cs) | `LogLevelSwitch` | 124 |
| [`Observability/Logging/SecretRedactor.cs`](../../src/Servora.Infrastructure/Observability/Logging/SecretRedactor.cs) | `SecretRedactor` | 79 |
| [`Observability/Logging/ServoraLogger.cs`](../../src/Servora.Infrastructure/Observability/Logging/ServoraLogger.cs) | `ServoraLogger` | 123 |
| [`Observability/Logging/ServoraLoggerProvider.cs`](../../src/Servora.Infrastructure/Observability/Logging/ServoraLoggerProvider.cs) | `ServoraLoggerProvider` | 37 |
| [`Observability/Logging/ServoraLoggingBuilderExtensions.cs`](../../src/Servora.Infrastructure/Observability/Logging/ServoraLoggingBuilderExtensions.cs) | `ServoraLoggingBuilderExtensions` | 43 |
| [`Observability/Logging/ServoraLoggingOptions.cs`](../../src/Servora.Infrastructure/Observability/Logging/ServoraLoggingOptions.cs) | `ServoraLoggingOptions` | 21 |
| [`Observability/Metrics/HeartbeatRegistry.cs`](../../src/Servora.Infrastructure/Observability/Metrics/HeartbeatRegistry.cs) | `HeartbeatRegistry` | 28 |
| [`Observability/Metrics/MinuteBucket.cs`](../../src/Servora.Infrastructure/Observability/Metrics/MinuteBucket.cs) | `MinuteBucket` | 91 |
| [`Observability/Metrics/ProcessMetricsSampler.cs`](../../src/Servora.Infrastructure/Observability/Metrics/ProcessMetricsSampler.cs) | `ProcessMetricsSampler` | 91 |
| [`Observability/Metrics/RequestMetricsCollector.cs`](../../src/Servora.Infrastructure/Observability/Metrics/RequestMetricsCollector.cs) | `RequestMetricsCollector` | 125 |
| [`Observability/Metrics/RouteCounter.cs`](../../src/Servora.Infrastructure/Observability/Metrics/RouteCounter.cs) | `RouteCounter` | 18 |
| [`Observability/ObservabilityMaintenanceService.cs`](../../src/Servora.Infrastructure/Observability/ObservabilityMaintenanceService.cs) | `ObservabilityMaintenanceService` | 113 |
| [`Persistence/AppDbContextFactory.cs`](../../src/Servora.Infrastructure/Persistence/AppDbContextFactory.cs) | `AppDbContextFactory` | 35 |
| [`Persistence/Configurations/Activity/ActivityEntryConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Activity/ActivityEntryConfiguration.cs) | `ActivityEntryConfiguration` | 21 |
| [`Persistence/Configurations/Activity/AttachmentConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Activity/AttachmentConfiguration.cs) | `AttachmentConfiguration` | 23 |
| [`Persistence/Configurations/Ai/AiAgentSettingConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Ai/AiAgentSettingConfiguration.cs) | `AiAgentSettingConfiguration` | 18 |
| [`Persistence/Configurations/Ai/AiConversationConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Ai/AiConversationConfiguration.cs) | `AiConversationConfiguration` | 18 |
| [`Persistence/Configurations/Ai/AiMessageConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Ai/AiMessageConfiguration.cs) | `AiMessageConfiguration` | 19 |
| [`Persistence/Configurations/Ai/AiProviderConfigConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Ai/AiProviderConfigConfiguration.cs) | `AiProviderConfigConfiguration` | 24 |
| [`Persistence/Configurations/Ai/AiToolCallConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Ai/AiToolCallConfiguration.cs) | `AiToolCallConfiguration` | 25 |
| [`Persistence/Configurations/Analytics/DashboardPinConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Analytics/DashboardPinConfiguration.cs) | `DashboardPinConfiguration` | 18 |
| [`Persistence/Configurations/Analytics/ReportDefinitionConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Analytics/ReportDefinitionConfiguration.cs) | `ReportDefinitionConfiguration` | 27 |
| [`Persistence/Configurations/Api/ApiKeyConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Api/ApiKeyConfiguration.cs) | `ApiKeyConfiguration` | 29 |
| [`Persistence/Configurations/Api/ApiKeyUsageDayConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Api/ApiKeyUsageDayConfiguration.cs) | `ApiKeyUsageDayConfiguration` | 18 |
| [`Persistence/Configurations/Approvals/ApprovalConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Approvals/ApprovalConfiguration.cs) | `ApprovalConfiguration` | 26 |
| [`Persistence/Configurations/Assets/AssetConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Assets/AssetConfiguration.cs) | `AssetConfiguration` | 39 |
| [`Persistence/Configurations/Automation/FlowConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Automation/FlowConfiguration.cs) | `FlowConfiguration` | 31 |
| [`Persistence/Configurations/Automation/FlowRunConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Automation/FlowRunConfiguration.cs) | `FlowRunConfiguration` | 30 |
| [`Persistence/Configurations/Automation/FlowRunStepConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Automation/FlowRunStepConfiguration.cs) | `FlowRunStepConfiguration` | 24 |
| [`Persistence/Configurations/Catalog/CatalogCategoryConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Catalog/CatalogCategoryConfiguration.cs) | `CatalogCategoryConfiguration` | 20 |
| [`Persistence/Configurations/Catalog/CatalogFavoriteConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Catalog/CatalogFavoriteConfiguration.cs) | `CatalogFavoriteConfiguration` | 21 |
| [`Persistence/Configurations/Catalog/CatalogItemConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Catalog/CatalogItemConfiguration.cs) | `CatalogItemConfiguration` | 37 |
| [`Persistence/Configurations/Catalog/CatalogSectionConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Catalog/CatalogSectionConfiguration.cs) | `CatalogSectionConfiguration` | 20 |
| [`Persistence/Configurations/Catalog/CatalogTaskConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Catalog/CatalogTaskConfiguration.cs) | `CatalogTaskConfiguration` | 23 |
| [`Persistence/Configurations/Catalog/CatalogVariableConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Catalog/CatalogVariableConfiguration.cs) | `CatalogVariableConfiguration` | 28 |
| [`Persistence/Configurations/Catalog/RequestConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Catalog/RequestConfiguration.cs) | `RequestConfiguration` | 21 |
| [`Persistence/Configurations/Catalog/RequestItemConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Catalog/RequestItemConfiguration.cs) | `RequestItemConfiguration` | 27 |
| [`Persistence/Configurations/Changes/ChangeRequestConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Changes/ChangeRequestConfiguration.cs) | `ChangeRequestConfiguration` | 28 |
| [`Persistence/Configurations/Changes/ChangeTaskConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Changes/ChangeTaskConfiguration.cs) | `ChangeTaskConfiguration` | 20 |
| [`Persistence/Configurations/Cmdb/CiClassConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Cmdb/CiClassConfiguration.cs) | `CiClassConfiguration` | 24 |
| [`Persistence/Configurations/Cmdb/CiRelationshipConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Cmdb/CiRelationshipConfiguration.cs) | `CiRelationshipConfiguration` | 24 |
| [`Persistence/Configurations/Cmdb/ConfigurationItemConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Cmdb/ConfigurationItemConfiguration.cs) | `ConfigurationItemConfiguration` | 30 |
| [`Persistence/Configurations/Configuration/OutboundEmailConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Configuration/OutboundEmailConfiguration.cs) | `OutboundEmailConfiguration` | 26 |
| [`Persistence/Configurations/Configuration/StoredSecretConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Configuration/StoredSecretConfiguration.cs) | `StoredSecretConfiguration` | 20 |
| [`Persistence/Configurations/Configuration/SystemSettingConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Configuration/SystemSettingConfiguration.cs) | `SystemSettingConfiguration` | 22 |
| [`Persistence/Configurations/Identity/DirectoryGroupMappingConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/DirectoryGroupMappingConfiguration.cs) | `DirectoryGroupMappingConfiguration` | 20 |
| [`Persistence/Configurations/Identity/DirectorySyncRunConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/DirectorySyncRunConfiguration.cs) | `DirectorySyncRunConfiguration` | 19 |
| [`Persistence/Configurations/Identity/GroupConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/GroupConfiguration.cs) | `GroupConfiguration` | 26 |
| [`Persistence/Configurations/Identity/GroupMemberConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/GroupMemberConfiguration.cs) | `GroupMemberConfiguration` | 17 |
| [`Persistence/Configurations/Identity/GroupRoleConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/GroupRoleConfiguration.cs) | `GroupRoleConfiguration` | 18 |
| [`Persistence/Configurations/Identity/RoleConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/RoleConfiguration.cs) | `RoleConfiguration` | 21 |
| [`Persistence/Configurations/Identity/RolePermissionConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/RolePermissionConfiguration.cs) | `RolePermissionConfiguration` | 18 |
| [`Persistence/Configurations/Identity/UserConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/UserConfiguration.cs) | `UserConfiguration` | 38 |
| [`Persistence/Configurations/Identity/UserRoleConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Identity/UserRoleConfiguration.cs) | `UserRoleConfiguration` | 18 |
| [`Persistence/Configurations/Integration/DataSourceConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Integration/DataSourceConfiguration.cs) | `DataSourceConfiguration` | 26 |
| [`Persistence/Configurations/Integration/DataSourceEndpointConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Integration/DataSourceEndpointConfiguration.cs) | `DataSourceEndpointConfiguration` | 26 |
| [`Persistence/Configurations/Integration/DataSourceExecutionLogConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Integration/DataSourceExecutionLogConfiguration.cs) | `DataSourceExecutionLogConfiguration` | 24 |
| [`Persistence/Configurations/Integration/ImportRowConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Integration/ImportRowConfiguration.cs) | `ImportRowConfiguration` | 20 |
| [`Persistence/Configurations/Integration/ImportRunConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Integration/ImportRunConfiguration.cs) | `ImportRunConfiguration` | 21 |
| [`Persistence/Configurations/Integration/ImportSetConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Integration/ImportSetConfiguration.cs) | `ImportSetConfiguration` | 28 |
| [`Persistence/Configurations/Integration/NetworkAllowListEntryConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Integration/NetworkAllowListEntryConfiguration.cs) | `NetworkAllowListEntryConfiguration` | 19 |
| [`Persistence/Configurations/Itsm/IncidentCategoryConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Itsm/IncidentCategoryConfiguration.cs) | `IncidentCategoryConfiguration` | 18 |
| [`Persistence/Configurations/Itsm/IncidentConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Itsm/IncidentConfiguration.cs) | `IncidentConfiguration` | 27 |
| [`Persistence/Configurations/Itsm/ProblemConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Itsm/ProblemConfiguration.cs) | `ProblemConfiguration` | 24 |
| [`Persistence/Configurations/Itsm/TaskRecordConfigurationExtensions.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Itsm/TaskRecordConfigurationExtensions.cs) | `TaskRecordConfigurationExtensions` | 36 |
| [`Persistence/Configurations/Knowledge/KnowledgeArticleCiConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Knowledge/KnowledgeArticleCiConfiguration.cs) | `KnowledgeArticleCiConfiguration` | 21 |
| [`Persistence/Configurations/Knowledge/KnowledgeArticleConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Knowledge/KnowledgeArticleConfiguration.cs) | `KnowledgeArticleConfiguration` | 32 |
| [`Persistence/Configurations/Knowledge/KnowledgeArticleVersionConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Knowledge/KnowledgeArticleVersionConfiguration.cs) | `KnowledgeArticleVersionConfiguration` | 23 |
| [`Persistence/Configurations/Knowledge/KnowledgeBaseConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Knowledge/KnowledgeBaseConfiguration.cs) | `KnowledgeBaseConfiguration` | 20 |
| [`Persistence/Configurations/Knowledge/KnowledgeCategoryConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Knowledge/KnowledgeCategoryConfiguration.cs) | `KnowledgeCategoryConfiguration` | 21 |
| [`Persistence/Configurations/Knowledge/KnowledgeFeedbackConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Knowledge/KnowledgeFeedbackConfiguration.cs) | `KnowledgeFeedbackConfiguration` | 19 |
| [`Persistence/Configurations/Mcp/McpInvocationConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Mcp/McpInvocationConfiguration.cs) | `McpInvocationConfiguration` | 24 |
| [`Persistence/Configurations/Mcp/McpToolSettingConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Mcp/McpToolSettingConfiguration.cs) | `McpToolSettingConfiguration` | 18 |
| [`Persistence/Configurations/Observability/AuditEventConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Observability/AuditEventConfiguration.cs) | `AuditEventConfiguration` | 34 |
| [`Persistence/Configurations/Platform/BusinessRuleConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/BusinessRuleConfiguration.cs) | `BusinessRuleConfiguration` | 22 |
| [`Persistence/Configurations/Platform/CustomFieldConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/CustomFieldConfiguration.cs) | `CustomFieldConfiguration` | 24 |
| [`Persistence/Configurations/Platform/CustomRecordConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/CustomRecordConfiguration.cs) | `CustomRecordConfiguration` | 26 |
| [`Persistence/Configurations/Platform/CustomTableConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/CustomTableConfiguration.cs) | `CustomTableConfiguration` | 24 |
| [`Persistence/Configurations/Platform/InAppNotificationConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/InAppNotificationConfiguration.cs) | `InAppNotificationConfiguration` | 22 |
| [`Persistence/Configurations/Platform/NotificationDefinitionConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/NotificationDefinitionConfiguration.cs) | `NotificationDefinitionConfiguration` | 27 |
| [`Persistence/Configurations/Platform/NotificationTemplateConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/NotificationTemplateConfiguration.cs) | `NotificationTemplateConfiguration` | 21 |
| [`Persistence/Configurations/Platform/NumberSequenceConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/NumberSequenceConfiguration.cs) | `NumberSequenceConfiguration` | 20 |
| [`Persistence/Configurations/Platform/RecordFieldValueConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/RecordFieldValueConfiguration.cs) | `RecordFieldValueConfiguration` | 23 |
| [`Persistence/Configurations/Platform/SlaDefinitionConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/SlaDefinitionConfiguration.cs) | `SlaDefinitionConfiguration` | 26 |
| [`Persistence/Configurations/Platform/TableLayoutConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/TableLayoutConfiguration.cs) | `TableLayoutConfiguration` | 20 |
| [`Persistence/Configurations/Platform/TaskSlaConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Platform/TaskSlaConfiguration.cs) | `TaskSlaConfiguration` | 21 |
| [`Persistence/Configurations/Portal/PortalAnnouncementConfiguration.cs`](../../src/Servora.Infrastructure/Persistence/Configurations/Portal/PortalAnnouncementConfiguration.cs) | `PortalAnnouncementConfiguration` | 21 |
| [`Persistence/DatabaseInitializer.cs`](../../src/Servora.Infrastructure/Persistence/DatabaseInitializer.cs) | `DatabaseInitializer` | 93 |
| [`Persistence/DatabaseNotConfiguredException.cs`](../../src/Servora.Infrastructure/Persistence/DatabaseNotConfiguredException.cs) | `DatabaseNotConfiguredException` | 6 |
| [`Persistence/DatabaseProviderRegistry.cs`](../../src/Servora.Infrastructure/Persistence/DatabaseProviderRegistry.cs) | `DatabaseProviderRegistry` | 20 |
| [`Persistence/DatabaseSettings.cs`](../../src/Servora.Infrastructure/Persistence/DatabaseSettings.cs) | `DatabaseSettings` | 7 |
| [`Persistence/DatabaseSettingsStore.cs`](../../src/Servora.Infrastructure/Persistence/DatabaseSettingsStore.cs) | `DatabaseSettingsStore` | 96 |
| [`Persistence/DbContextOptionsProvider.cs`](../../src/Servora.Infrastructure/Persistence/DbContextOptionsProvider.cs) | `DbContextOptionsProvider` | 50 |
| [`Persistence/IDatabaseProvider.cs`](../../src/Servora.Infrastructure/Persistence/IDatabaseProvider.cs) | `IDatabaseProvider` | 36 |
| [`Persistence/PendingRecordChange.cs`](../../src/Servora.Infrastructure/Persistence/PendingRecordChange.cs) | `PendingRecordChange` | 30 |
| … 22 weitere | | |

## Änderungen

- 08.11.2026 [`7e3fe5fa`](https://github.com/flattifabi/Servora/commit/7e3fe5fa113399c29e427692ad9e7e615e3c1e0e) Start without sample data and add Reset data with a backup first – flattinger.fabian
- 08.11.2026 [`698569cb`](https://github.com/flattifabi/Servora/commit/698569cb22f3d34463465bdf914c56181b248656) P-1: Self-service portal and catalog redesign – flattinger.fabian
- 08.11.2026 [`88feccff`](https://github.com/flattifabi/Servora/commit/88feccff9364fe73263bec5e8d822ae900a0cdaa) P-1: Self-service portal and catalog redesign – flattinger.fabian
- 08.11.2026 [`d653e760`](https://github.com/flattifabi/Servora/commit/d653e760d0f6b77dd4da28a0dd6499fd602aa624) D-1: Design system redesign (light, calm, brand-derived palette) – flattinger.fabian
- 08.11.2026 [`2a38c444`](https://github.com/flattifabi/Servora/commit/2a38c4447837b729f6b182fa54f81bc2601729b3) D-1: Design system redesign (light, calm, brand-derived palette) – flattinger.fabian
- 08.11.2026 [`721e3fff`](https://github.com/flattifabi/Servora/commit/721e3fffc824fee8e55fa8663bec0289bcdb178c) T-13: remove unreachable EnsureCreated paths; setup refuses unmigratable databases – flattinger.fabian
- 08.11.2026 [`1f606adf`](https://github.com/flattifabi/Servora/commit/1f606adfd6542448e62587f4373ee4569c39d0a6) T-13: remove unreachable EnsureCreated paths; setup refuses unmigratable databases – flattinger.fabian
- 08.11.2026 [`1b022cd4`](https://github.com/flattifabi/Servora/commit/1b022cd452f3408b46e785c179775e4467038113) T-13b: Cross-module integration – flattinger.fabian
<!-- copit:generated:end -->

## Zweck

_Wofür ist dieses Modul da? – wird vom Doku-Agent ergänzt oder von Hand gepflegt._

## Wichtige Abläufe

_–_
