<!-- copit:generated:start – dieser Block wird von Copit neu erzeugt -->
# Servora.Tests.Unit

[← Architektur](README.md) · Pfad [`tests/Servora.Tests.Unit`](../../tests/Servora.Tests.Unit) · csproj · C# · 247 Dateien · 20 870 Zeilen

## Abhängigkeiten

- **nutzt:** [Servora.Domain](servora-domain.md), [Servora.Application](servora-application.md), [Servora.Infrastructure](servora-infrastructure.md), [Servora.Persistence.Sqlite](servora-persistence-sqlite.md), [Servora.Persistence.SqlServer](servora-persistence-sqlserver.md), [Servora.Persistence.PostgreSql](servora-persistence-postgresql.md), [Servora.Installer](servora-installer.md), [Servora.Web](servora-web.md)
- **Pakete:** `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, `Microsoft.EntityFrameworkCore.Sqlite`

**Namespaces:** `Servora.Tests.Unit.Ai`, `Servora.Tests.Unit.Ai.Fakes`, `Servora.Tests.Unit.Api`, `Servora.Tests.Unit.Api.Fakes`, `Servora.Tests.Unit.Automation`, `Servora.Tests.Unit.Automation.Fakes`, `Servora.Tests.Unit.Backup`, `Servora.Tests.Unit.Backup.Infrastructure`, `Servora.Tests.Unit.Backup.Migrations`, `Servora.Tests.Unit.Backup.Model`, `Servora.Tests.Unit.Catalog`, `Servora.Tests.Unit.Configuration`, `Servora.Tests.Unit.Host`, `Servora.Tests.Unit.Identity`, `Servora.Tests.Unit.Installer`, `Servora.Tests.Unit.Installer.Fakes`, `Servora.Tests.Unit.Integration`, `Servora.Tests.Unit.Itsm`, `Servora.Tests.Unit.KnowledgeCmdb`, `Servora.Tests.Unit.Mcp`

## Dateien

| Datei | Typen / Exporte | Zeilen |
|---|---|---|
| [`Ai/AiAssistantServiceTests.cs`](../../tests/Servora.Tests.Unit/Ai/AiAssistantServiceTests.cs) | `AiAssistantServiceTests` | 194 |
| [`Ai/AiOrchestratorTests.cs`](../../tests/Servora.Tests.Unit/Ai/AiOrchestratorTests.cs) | `AiOrchestratorTests` | 234 |
| [`Ai/AiPermissionIntersectionTests.cs`](../../tests/Servora.Tests.Unit/Ai/AiPermissionIntersectionTests.cs) | `AiPermissionIntersectionTests` | 65 |
| [`Ai/AiProviderClientTests.cs`](../../tests/Servora.Tests.Unit/Ai/AiProviderClientTests.cs) | `AiProviderClientTests` | 157 |
| [`Ai/Fakes/AiTestServices.cs`](../../tests/Servora.Tests.Unit/Ai/Fakes/AiTestServices.cs) | `AiTestServices` | 87 |
| [`Ai/Fakes/ScriptedChatClient.cs`](../../tests/Servora.Tests.Unit/Ai/Fakes/ScriptedChatClient.cs) | `ScriptedChatClient` | 35 |
| [`Ai/Fakes/StubHttpClientFactory.cs`](../../tests/Servora.Tests.Unit/Ai/Fakes/StubHttpClientFactory.cs) | `StubHttpClientFactory` | 10 |
| [`Ai/Fakes/StubHttpHandler.cs`](../../tests/Servora.Tests.Unit/Ai/Fakes/StubHttpHandler.cs) | `StubHttpHandler` | 25 |
| [`Api/ApiKeyIpRangesTests.cs`](../../tests/Servora.Tests.Unit/Api/ApiKeyIpRangesTests.cs) | `ApiKeyIpRangesTests` | 40 |
| [`Api/ApiKeyLifecycleTests.cs`](../../tests/Servora.Tests.Unit/Api/ApiKeyLifecycleTests.cs) | `ApiKeyLifecycleTests` | 208 |
| [`Api/ApiKeyScopePolicyTests.cs`](../../tests/Servora.Tests.Unit/Api/ApiKeyScopePolicyTests.cs) | `ApiKeyScopePolicyTests` | 69 |
| [`Api/ApiKeyTokensTests.cs`](../../tests/Servora.Tests.Unit/Api/ApiKeyTokensTests.cs) | `ApiKeyTokensTests` | 91 |
| [`Api/Fakes/InMemorySecretStore.cs`](../../tests/Servora.Tests.Unit/Api/Fakes/InMemorySecretStore.cs) | `InMemorySecretStore` | 31 |
| [`Api/Fakes/RecordingAuditService.cs`](../../tests/Servora.Tests.Unit/Api/Fakes/RecordingAuditService.cs) | `RecordingAuditService` | 22 |
| [`Api/Fakes/TestClock.cs`](../../tests/Servora.Tests.Unit/Api/Fakes/TestClock.cs) | `TestClock` | 11 |
| [`Api/Fakes/TestCurrentUser.cs`](../../tests/Servora.Tests.Unit/Api/Fakes/TestCurrentUser.cs) | `TestCurrentUser` | 65 |
| [`Api/Fakes/TestDatabase.cs`](../../tests/Servora.Tests.Unit/Api/Fakes/TestDatabase.cs) | `TestDatabase` | 44 |
| [`Api/Fakes/TestPermissionService.cs`](../../tests/Servora.Tests.Unit/Api/Fakes/TestPermissionService.cs) | `TestPermissionService` | 33 |
| [`Automation/AutomationScenarioTests.cs`](../../tests/Servora.Tests.Unit/Automation/AutomationScenarioTests.cs) | `AutomationScenarioTests` | 268 |
| [`Automation/AutomationTestHost.cs`](../../tests/Servora.Tests.Unit/Automation/AutomationTestHost.cs) | `AutomationTestHost` | 193 |
| [`Automation/CronExpressionTests.cs`](../../tests/Servora.Tests.Unit/Automation/CronExpressionTests.cs) | `CronExpressionTests` | 141 |
| [`Automation/Fakes/FakeApprovalService.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/FakeApprovalService.cs) | `FakeApprovalService` | 33 |
| [`Automation/Fakes/FakeDnsResolver.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/FakeDnsResolver.cs) | `FakeDnsResolver` | 16 |
| [`Automation/Fakes/FakeTableRegistry.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/FakeTableRegistry.cs) | `FakeTableRegistry` | 55 |
| [`Automation/Fakes/FlakyAction.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/FlakyAction.cs) | `FlakyAction` | 33 |
| [`Automation/Fakes/InMemoryRecordService.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/InMemoryRecordService.cs) | `InMemoryRecordService` | 84 |
| [`Automation/Fakes/InMemorySecretStore.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/InMemorySecretStore.cs) | `InMemorySecretStore` | 32 |
| [`Automation/Fakes/RecordingAuditService.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/RecordingAuditService.cs) | `RecordingAuditService` | 19 |
| [`Automation/Fakes/RecordingEmailSender.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/RecordingEmailSender.cs) | `RecordingEmailSender` | 19 |
| [`Automation/Fakes/SimpleConditionEvaluator.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/SimpleConditionEvaluator.cs) | `SimpleConditionEvaluator` | 40 |
| [`Automation/Fakes/StaticAllowListProvider.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/StaticAllowListProvider.cs) | `StaticAllowListProvider` | 21 |
| [`Automation/Fakes/StubDataSourceInvoker.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/StubDataSourceInvoker.cs) | `StubDataSourceInvoker` | 34 |
| [`Automation/Fakes/TestClock.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/TestClock.cs) | `TestClock` | 15 |
| [`Automation/Fakes/TestCurrentUser.cs`](../../tests/Servora.Tests.Unit/Automation/Fakes/TestCurrentUser.cs) | `TestCurrentUser` | 48 |
| [`Automation/FlowEngineTests.cs`](../../tests/Servora.Tests.Unit/Automation/FlowEngineTests.cs) | `FlowEngineTests` | 275 |
| [`Automation/FlowServiceTests.cs`](../../tests/Servora.Tests.Unit/Automation/FlowServiceTests.cs) | `FlowServiceTests` | 203 |
| [`Automation/FlowTemplateTests.cs`](../../tests/Servora.Tests.Unit/Automation/FlowTemplateTests.cs) | `FlowTemplateTests` | 107 |
| [`Automation/IntegrationSeed.cs`](../../tests/Servora.Tests.Unit/Automation/IntegrationSeed.cs) | `IntegrationSeed` | 39 |
| [`Automation/TestSteps.cs`](../../tests/Servora.Tests.Unit/Automation/TestSteps.cs) | `TestSteps` | 54 |
| [`Backup/BackupArchiveIntegrityTests.cs`](../../tests/Servora.Tests.Unit/Backup/BackupArchiveIntegrityTests.cs) | `BackupArchiveIntegrityTests` | 186 |
| [`Backup/BackupCommandLineTests.cs`](../../tests/Servora.Tests.Unit/Backup/BackupCommandLineTests.cs) | `BackupCommandLineTests` | 116 |
| [`Backup/BackupFormatTests.cs`](../../tests/Servora.Tests.Unit/Backup/BackupFormatTests.cs) | `BackupFormatTests` | 253 |
| [`Backup/BackupRetentionTests.cs`](../../tests/Servora.Tests.Unit/Backup/BackupRetentionTests.cs) | `BackupRetentionTests` | 93 |
| [`Backup/BackupScheduleCalculatorTests.cs`](../../tests/Servora.Tests.Unit/Backup/BackupScheduleCalculatorTests.cs) | `BackupScheduleCalculatorTests` | 134 |
| [`Backup/BackupSchedulePlannerTests.cs`](../../tests/Servora.Tests.Unit/Backup/BackupSchedulePlannerTests.cs) | `BackupSchedulePlannerTests` | 96 |
| [`Backup/BackupSchedulerServiceTests.cs`](../../tests/Servora.Tests.Unit/Backup/BackupSchedulerServiceTests.cs) | `BackupSchedulerServiceTests` | 97 |
| [`Backup/BackupServiceTests.cs`](../../tests/Servora.Tests.Unit/Backup/BackupServiceTests.cs) | `BackupServiceTests` | 305 |
| [`Backup/Infrastructure/BackupTestHost.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/BackupTestHost.cs) | `BackupTestHost` | 98 |
| [`Backup/Infrastructure/DatabaseSnapshot.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/DatabaseSnapshot.cs) | `DatabaseSnapshot` | 71 |
| [`Backup/Infrastructure/InMemorySecretStore.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/InMemorySecretStore.cs) | `InMemorySecretStore` | 31 |
| [`Backup/Infrastructure/ManualTimeProvider.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/ManualTimeProvider.cs) | `ManualTimeProvider` | 21 |
| [`Backup/Infrastructure/RecordingAuditService.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/RecordingAuditService.cs) | `RecordingAuditService` | 22 |
| [`Backup/Infrastructure/RecordingRestarter.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/RecordingRestarter.cs) | `RecordingRestarter` | 17 |
| [`Backup/Infrastructure/StaticPasswordSource.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/StaticPasswordSource.cs) | `StaticPasswordSource` | 14 |
| [`Backup/Infrastructure/TestAppPaths.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/TestAppPaths.cs) | `TestAppPaths` | 51 |
| [`Backup/Infrastructure/TestBackupDatabase.cs`](../../tests/Servora.Tests.Unit/Backup/Infrastructure/TestBackupDatabase.cs) | `TestBackupDatabase` | 19 |
| [`Backup/MigrationRestoreTests.cs`](../../tests/Servora.Tests.Unit/Backup/MigrationRestoreTests.cs) | `MigrationRestoreTests` | 213 |
| [`Backup/Migrations/FailingNoteAddTagMigration.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/FailingNoteAddTagMigration.cs) | `FailingNoteAddTagMigration` | 21 |
| [`Backup/Migrations/FailingNoteBrokenMigration.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/FailingNoteBrokenMigration.cs) | `FailingNoteBrokenMigration` | 23 |
| [`Backup/Migrations/FailingNoteInitialMigration.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/FailingNoteInitialMigration.cs) | `FailingNoteInitialMigration` | 21 |
| [`Backup/Migrations/FailingNoteLabContext.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/FailingNoteLabContext.cs) | `FailingNoteLabContext` | 22 |
| [`Backup/Migrations/LabNote.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/LabNote.cs) | `LabNote` | 18 |
| [`Backup/Migrations/NoteAddTagMigration.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/NoteAddTagMigration.cs) | `NoteAddTagMigration` | 21 |
| [`Backup/Migrations/NoteInitialMigration.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/NoteInitialMigration.cs) | `NoteInitialMigration` | 21 |
| [`Backup/Migrations/NoteLabContext.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/NoteLabContext.cs) | `NoteLabContext` | 22 |
| [`Backup/Migrations/NoteMigrationSteps.cs`](../../tests/Servora.Tests.Unit/Backup/Migrations/NoteMigrationSteps.cs) | `NoteMigrationSteps` | 87 |
| [`Backup/Model/LabBadge.cs`](../../tests/Servora.Tests.Unit/Backup/Model/LabBadge.cs) | `LabBadge` | 36 |
| [`Backup/Model/LabContext.cs`](../../tests/Servora.Tests.Unit/Backup/Model/LabContext.cs) | `LabContext` | 42 |
| [`Backup/Model/LabDepartment.cs`](../../tests/Servora.Tests.Unit/Backup/Model/LabDepartment.cs) | `LabDepartment` | 18 |
| [`Backup/Model/LabEmployee.cs`](../../tests/Servora.Tests.Unit/Backup/Model/LabEmployee.cs) | `LabEmployee` | 24 |
| [`Backup/PendingRestoreProcessorTests.cs`](../../tests/Servora.Tests.Unit/Backup/PendingRestoreProcessorTests.cs) | `PendingRestoreProcessorTests` | 88 |
| [`Backup/SqliteRoundTripTests.cs`](../../tests/Servora.Tests.Unit/Backup/SqliteRoundTripTests.cs) | `SqliteRoundTripTests` | 213 |
| [`Catalog/CatalogChoiceOptionTests.cs`](../../tests/Servora.Tests.Unit/Catalog/CatalogChoiceOptionTests.cs) | `CatalogChoiceOptionTests` | 106 |
| [`Catalog/CatalogPortalServiceTests.cs`](../../tests/Servora.Tests.Unit/Catalog/CatalogPortalServiceTests.cs) | `CatalogPortalServiceTests` | 216 |
| [`Catalog/CatalogPriceCalculatorTests.cs`](../../tests/Servora.Tests.Unit/Catalog/CatalogPriceCalculatorTests.cs) | `CatalogPriceCalculatorTests` | 96 |
| [`Catalog/CatalogSeederTests.cs`](../../tests/Servora.Tests.Unit/Catalog/CatalogSeederTests.cs) | `CatalogSeederTests` | 101 |
| [`Configuration/ConnectionStringComposerTests.cs`](../../tests/Servora.Tests.Unit/Configuration/ConnectionStringComposerTests.cs) | `ConnectionStringComposerTests` | 90 |
| [`Configuration/EmailServicesTests.cs`](../../tests/Servora.Tests.Unit/Configuration/EmailServicesTests.cs) | `EmailServicesTests` | 218 |
| [`Configuration/ExtraDefinitions.cs`](../../tests/Servora.Tests.Unit/Configuration/ExtraDefinitions.cs) | `ExtraDefinitions` | 14 |
| [`Configuration/FixedClock.cs`](../../tests/Servora.Tests.Unit/Configuration/FixedClock.cs) | `FixedClock` | 11 |
| [`Configuration/InMemorySecretStore.cs`](../../tests/Servora.Tests.Unit/Configuration/InMemorySecretStore.cs) | `InMemorySecretStore` | 31 |
| [`Configuration/LogoImageValidatorTests.cs`](../../tests/Servora.Tests.Unit/Configuration/LogoImageValidatorTests.cs) | `LogoImageValidatorTests` | 30 |
| [`Configuration/LoopbackSmtpServer.cs`](../../tests/Servora.Tests.Unit/Configuration/LoopbackSmtpServer.cs) | `LoopbackSmtpServer` | 145 |
| [`Configuration/OutboxRetryPolicyTests.cs`](../../tests/Servora.Tests.Unit/Configuration/OutboxRetryPolicyTests.cs) | `OutboxRetryPolicyTests` | 29 |
| [`Configuration/RecordingAuditService.cs`](../../tests/Servora.Tests.Unit/Configuration/RecordingAuditService.cs) | `RecordingAuditService` | 18 |
| [`Configuration/RecordingSmtpTransport.cs`](../../tests/Servora.Tests.Unit/Configuration/RecordingSmtpTransport.cs) | `RecordingSmtpTransport` | 23 |
| [`Configuration/SecretAdminServiceTests.cs`](../../tests/Servora.Tests.Unit/Configuration/SecretAdminServiceTests.cs) | `SecretAdminServiceTests` | 96 |
| [`Configuration/SettingValueParserTests.cs`](../../tests/Servora.Tests.Unit/Configuration/SettingValueParserTests.cs) | `SettingValueParserTests` | 143 |
| [`Configuration/SetupSecurityTests.cs`](../../tests/Servora.Tests.Unit/Configuration/SetupSecurityTests.cs) | `SetupSecurityTests` | 59 |
| [`Configuration/SmtpSettingsValidatorTests.cs`](../../tests/Servora.Tests.Unit/Configuration/SmtpSettingsValidatorTests.cs) | `SmtpSettingsValidatorTests` | 115 |
| [`Configuration/SmtpTransportTests.cs`](../../tests/Servora.Tests.Unit/Configuration/SmtpTransportTests.cs) | `SmtpTransportTests` | 85 |
| [`Configuration/SqliteTestDatabase.cs`](../../tests/Servora.Tests.Unit/Configuration/SqliteTestDatabase.cs) | `SqliteTestDatabase` | 33 |
| [`Configuration/SystemSettingsServiceTests.cs`](../../tests/Servora.Tests.Unit/Configuration/SystemSettingsServiceTests.cs) | `SystemSettingsServiceTests` | 164 |
| [`Configuration/TestAppPaths.cs`](../../tests/Servora.Tests.Unit/Configuration/TestAppPaths.cs) | `TestAppPaths` | 40 |
| [`Configuration/TestCurrentUser.cs`](../../tests/Servora.Tests.Unit/Configuration/TestCurrentUser.cs) | `TestCurrentUser` | 39 |
| [`Host/ApiProblemResponseTests.cs`](../../tests/Servora.Tests.Unit/Host/ApiProblemResponseTests.cs) | `ApiProblemResponseTests` | 163 |
| [`Host/BrandingStateTests.cs`](../../tests/Servora.Tests.Unit/Host/BrandingStateTests.cs) | `BrandingStateTests` | 77 |
| [`Host/InstanceCookieNamesTests.cs`](../../tests/Servora.Tests.Unit/Host/InstanceCookieNamesTests.cs) | `InstanceCookieNamesTests` | 82 |
| [`Host/StubBrandingService.cs`](../../tests/Servora.Tests.Unit/Host/StubBrandingService.cs) | `StubBrandingService` | 20 |
| [`Identity/AuthPolicySettingsTests.cs`](../../tests/Servora.Tests.Unit/Identity/AuthPolicySettingsTests.cs) | `AuthPolicySettingsTests` | 64 |
| [`Identity/BuiltInRoleGrantSeedingTests.cs`](../../tests/Servora.Tests.Unit/Identity/BuiltInRoleGrantSeedingTests.cs) | `BuiltInRoleGrantSeedingTests` | 143 |
| [`Identity/DirectoryLoginNameTests.cs`](../../tests/Servora.Tests.Unit/Identity/DirectoryLoginNameTests.cs) | `DirectoryLoginNameTests` | 64 |
| [`Identity/DirectoryProvisioningServiceTests.cs`](../../tests/Servora.Tests.Unit/Identity/DirectoryProvisioningServiceTests.cs) | `DirectoryProvisioningServiceTests` | 186 |
| [`Identity/DirectoryRoleMapperTests.cs`](../../tests/Servora.Tests.Unit/Identity/DirectoryRoleMapperTests.cs) | `DirectoryRoleMapperTests` | 112 |
| [`Identity/DirectorySettingsValidatorTests.cs`](../../tests/Servora.Tests.Unit/Identity/DirectorySettingsValidatorTests.cs) | `DirectorySettingsValidatorTests` | 65 |
| [`Identity/FakeCurrentUser.cs`](../../tests/Servora.Tests.Unit/Identity/FakeCurrentUser.cs) | `FakeCurrentUser` | 40 |
| [`Identity/FakeDirectoryClient.cs`](../../tests/Servora.Tests.Unit/Identity/FakeDirectoryClient.cs) | `FakeDirectoryClient` | 31 |
| [`Identity/FakeDirectoryConfigurationProvider.cs`](../../tests/Servora.Tests.Unit/Identity/FakeDirectoryConfigurationProvider.cs) | `FakeDirectoryConfigurationProvider` | 20 |
| [`Identity/FixedClock.cs`](../../tests/Servora.Tests.Unit/Identity/FixedClock.cs) | `FixedClock` | 11 |
| [`Identity/GroupAndUserEscalationTests.cs`](../../tests/Servora.Tests.Unit/Identity/GroupAndUserEscalationTests.cs) | `GroupAndUserEscalationTests` | 179 |
| [`Identity/IdentityTestDatabase.cs`](../../tests/Servora.Tests.Unit/Identity/IdentityTestDatabase.cs) | `IdentityTestDatabase` | 33 |
| [`Identity/LdapFilterTests.cs`](../../tests/Servora.Tests.Unit/Identity/LdapFilterTests.cs) | `LdapFilterTests` | 111 |
| [`Identity/PasswordPolicyTests.cs`](../../tests/Servora.Tests.Unit/Identity/PasswordPolicyTests.cs) | `PasswordPolicyTests` | 30 |
| [`Identity/PrivilegeEscalationGuardTests.cs`](../../tests/Servora.Tests.Unit/Identity/PrivilegeEscalationGuardTests.cs) | `PrivilegeEscalationGuardTests` | 82 |
| [`Identity/RecordingAuditService.cs`](../../tests/Servora.Tests.Unit/Identity/RecordingAuditService.cs) | `RecordingAuditService` | 18 |
| [`Identity/RoleAdminServiceTests.cs`](../../tests/Servora.Tests.Unit/Identity/RoleAdminServiceTests.cs) | `RoleAdminServiceTests` | 143 |
| [`Identity/SidFormatterTests.cs`](../../tests/Servora.Tests.Unit/Identity/SidFormatterTests.cs) | `SidFormatterTests` | 41 |
| [`Identity/SignInPolicyTests.cs`](../../tests/Servora.Tests.Unit/Identity/SignInPolicyTests.cs) | `SignInPolicyTests` | 90 |
| [`Identity/WindowsSignInServiceTests.cs`](../../tests/Servora.Tests.Unit/Identity/WindowsSignInServiceTests.cs) | `WindowsSignInServiceTests` | 214 |
| [`Installer/BackupManagerTests.cs`](../../tests/Servora.Tests.Unit/Installer/BackupManagerTests.cs) | `BackupManagerTests` | 81 |
| [`Installer/CommandLineParserTests.cs`](../../tests/Servora.Tests.Unit/Installer/CommandLineParserTests.cs) | `CommandLineParserTests` | 117 |
| [`Installer/Fakes/FakeEventLogRegistrar.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/FakeEventLogRegistrar.cs) | `FakeEventLogRegistrar` | 17 |
| [`Installer/Fakes/FakeHealthProbe.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/FakeHealthProbe.cs) | `FakeHealthProbe` | 22 |
| [`Installer/Fakes/FakeInstallerEnvironment.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/FakeInstallerEnvironment.cs) | `FakeInstallerEnvironment` | 36 |
| [`Installer/Fakes/FakePayloadSource.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/FakePayloadSource.cs) | `FakePayloadSource` | 31 |
| [`Installer/Fakes/FakePortChecker.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/FakePortChecker.cs) | `FakePortChecker` | 14 |
| [`Installer/Fakes/FakeProcessRunner.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/FakeProcessRunner.cs) | `FakeProcessRunner` | 34 |
| [`Installer/Fakes/FakeServiceManager.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/FakeServiceManager.cs) | `FakeServiceManager` | 98 |
| [`Installer/Fakes/FixedTimeProvider.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/FixedTimeProvider.cs) | `FixedTimeProvider` | 13 |
| [`Installer/Fakes/InMemoryFileSystem.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/InMemoryFileSystem.cs) | `InMemoryFileSystem` | 161 |
| [`Installer/Fakes/InstallerTestHost.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/InstallerTestHost.cs) | `InstallerTestHost` | 103 |
| [`Installer/Fakes/RecordingUi.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/RecordingUi.cs) | `RecordingUi` | 80 |
| [`Installer/Fakes/TempEnvironment.cs`](../../tests/Servora.Tests.Unit/Installer/Fakes/TempEnvironment.cs) | `TempEnvironment` | 33 |
| [`Installer/HealthMonitorTests.cs`](../../tests/Servora.Tests.Unit/Installer/HealthMonitorTests.cs) | `HealthMonitorTests` | 58 |
| [`Installer/HealthUrlResolverTests.cs`](../../tests/Servora.Tests.Unit/Installer/HealthUrlResolverTests.cs) | `HealthUrlResolverTests` | 42 |
| [`Installer/InstallerAppTests.cs`](../../tests/Servora.Tests.Unit/Installer/InstallerAppTests.cs) | `InstallerAppTests` | 114 |
| [`Installer/InstallWorkflowTests.cs`](../../tests/Servora.Tests.Unit/Installer/InstallWorkflowTests.cs) | `InstallWorkflowTests` | 204 |
| [`Installer/InstanceSettingsFileTests.cs`](../../tests/Servora.Tests.Unit/Installer/InstanceSettingsFileTests.cs) | `InstanceSettingsFileTests` | 81 |
| [`Installer/LayoutResolverTests.cs`](../../tests/Servora.Tests.Unit/Installer/LayoutResolverTests.cs) | `LayoutResolverTests` | 79 |
| [`Installer/PayloadSourceTests.cs`](../../tests/Servora.Tests.Unit/Installer/PayloadSourceTests.cs) | `PayloadSourceTests` | 105 |
| [`Installer/ProductVersionTests.cs`](../../tests/Servora.Tests.Unit/Installer/ProductVersionTests.cs) | `ProductVersionTests` | 40 |
| [`Installer/SystemCommandBuilderTests.cs`](../../tests/Servora.Tests.Unit/Installer/SystemCommandBuilderTests.cs) | `SystemCommandBuilderTests` | 95 |
| [`Installer/UninstallWorkflowTests.cs`](../../tests/Servora.Tests.Unit/Installer/UninstallWorkflowTests.cs) | `UninstallWorkflowTests` | 113 |
| [`Installer/UpdateWorkflowTests.cs`](../../tests/Servora.Tests.Unit/Installer/UpdateWorkflowTests.cs) | `UpdateWorkflowTests` | 228 |
| [`Installer/WindowsServiceManagerTests.cs`](../../tests/Servora.Tests.Unit/Installer/WindowsServiceManagerTests.cs) | `WindowsServiceManagerTests` | 46 |
| [`Integration/DataSourceAdminServiceTests.cs`](../../tests/Servora.Tests.Unit/Integration/DataSourceAdminServiceTests.cs) | `DataSourceAdminServiceTests` | 141 |
| [`Integration/HttpDataSourceInvokerTests.cs`](../../tests/Servora.Tests.Unit/Integration/HttpDataSourceInvokerTests.cs) | `HttpDataSourceInvokerTests` | 218 |
| [`Integration/ImportSetTests.cs`](../../tests/Servora.Tests.Unit/Integration/ImportSetTests.cs) | `ImportSetTests` | 174 |
| [`Integration/LiveDataSourceTests.cs`](../../tests/Servora.Tests.Unit/Integration/LiveDataSourceTests.cs) | `LiveDataSourceTests` | 62 |
| [`Integration/NetworkAddressPolicyTests.cs`](../../tests/Servora.Tests.Unit/Integration/NetworkAddressPolicyTests.cs) | `NetworkAddressPolicyTests` | 76 |
| [`Integration/SsrfGuardTests.cs`](../../tests/Servora.Tests.Unit/Integration/SsrfGuardTests.cs) | `SsrfGuardTests` | 99 |
| [`Integration/StubHttpClientFactory.cs`](../../tests/Servora.Tests.Unit/Integration/StubHttpClientFactory.cs) | `StubHttpClientFactory` | 10 |
| [`Integration/StubHttpMessageHandler.cs`](../../tests/Servora.Tests.Unit/Integration/StubHttpMessageHandler.cs) | `StubHttpMessageHandler` | 19 |
| [`Itsm/FakeCurrentUser.cs`](../../tests/Servora.Tests.Unit/Itsm/FakeCurrentUser.cs) | `FakeCurrentUser` | 48 |
| [`Itsm/FixedClock.cs`](../../tests/Servora.Tests.Unit/Itsm/FixedClock.cs) | `FixedClock` | 11 |
| [`Itsm/IncidentServiceTests.cs`](../../tests/Servora.Tests.Unit/Itsm/IncidentServiceTests.cs) | `IncidentServiceTests` | 221 |
| [`Itsm/IncidentStateMachineTests.cs`](../../tests/Servora.Tests.Unit/Itsm/IncidentStateMachineTests.cs) | `IncidentStateMachineTests` | 80 |
| [`Itsm/ItsmSavingHookTests.cs`](../../tests/Servora.Tests.Unit/Itsm/ItsmSavingHookTests.cs) | `ItsmSavingHookTests` | 133 |
| [`Itsm/ItsmTestHost.cs`](../../tests/Servora.Tests.Unit/Itsm/ItsmTestHost.cs) | `ItsmTestHost` | 90 |
| [`Itsm/PriorityMatrixTests.cs`](../../tests/Servora.Tests.Unit/Itsm/PriorityMatrixTests.cs) | `PriorityMatrixTests` | 19 |
| [`Itsm/ProblemStateMachineTests.cs`](../../tests/Servora.Tests.Unit/Itsm/ProblemStateMachineTests.cs) | `ProblemStateMachineTests` | 71 |
| [`KnowledgeCmdb/AssetDisplayTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/AssetDisplayTests.cs) | `AssetDisplayTests` | 73 |
| [`KnowledgeCmdb/CiAttributeSchemaTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/CiAttributeSchemaTests.cs) | `CiAttributeSchemaTests` | 97 |
| [`KnowledgeCmdb/CiGraphBuilderTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/CiGraphBuilderTests.cs) | `CiGraphBuilderTests` | 140 |
| [`KnowledgeCmdb/CmdbAndAssetServiceTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/CmdbAndAssetServiceTests.cs) | `CmdbAndAssetServiceTests` | 170 |
| [`KnowledgeCmdb/KnowledgeCmdbTestDatabase.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/KnowledgeCmdbTestDatabase.cs) | `KnowledgeCmdbTestDatabase` | 33 |
| [`KnowledgeCmdb/KnowledgeRankerTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/KnowledgeRankerTests.cs) | `KnowledgeRankerTests` | 60 |
| [`KnowledgeCmdb/KnowledgeServiceWorkflowTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/KnowledgeServiceWorkflowTests.cs) | `KnowledgeServiceWorkflowTests` | 181 |
| [`KnowledgeCmdb/LifecycleRulesTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/LifecycleRulesTests.cs) | `LifecycleRulesTests` | 55 |
| [`KnowledgeCmdb/RecordingAuditService.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/RecordingAuditService.cs) | `RecordingAuditService` | 18 |
| [`KnowledgeCmdb/SafeMarkdownRenderingTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/SafeMarkdownRenderingTests.cs) | `SafeMarkdownRenderingTests` | 106 |
| [`KnowledgeCmdb/SafeMarkdownSecurityTests.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/SafeMarkdownSecurityTests.cs) | `SafeMarkdownSecurityTests` | 181 |
| [`KnowledgeCmdb/TestActor.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/TestActor.cs) | `TestActor` | 42 |
| [`KnowledgeCmdb/TestClock.cs`](../../tests/Servora.Tests.Unit/KnowledgeCmdb/TestClock.cs) | `TestClock` | 11 |
| [`Mcp/Fakes/FakeMcpTool.cs`](../../tests/Servora.Tests.Unit/Mcp/Fakes/FakeMcpTool.cs) | `FakeMcpTool` | 68 |
| [`Mcp/Fakes/RecordingMcpInvocationLog.cs`](../../tests/Servora.Tests.Unit/Mcp/Fakes/RecordingMcpInvocationLog.cs) | `RecordingMcpInvocationLog` | 18 |
| [`Mcp/Fakes/StaticMcpRuntimeStateProvider.cs`](../../tests/Servora.Tests.Unit/Mcp/Fakes/StaticMcpRuntimeStateProvider.cs) | `StaticMcpRuntimeStateProvider` | 23 |
| [`Mcp/JsonSchemaValidatorTests.cs`](../../tests/Servora.Tests.Unit/Mcp/JsonSchemaValidatorTests.cs) | `JsonSchemaValidatorTests` | 81 |
| [`Mcp/McpServerTests.cs`](../../tests/Servora.Tests.Unit/Mcp/McpServerTests.cs) | `McpServerTests` | 307 |
| [`Observability/AnalyticsServiceTests.cs`](../../tests/Servora.Tests.Unit/Observability/AnalyticsServiceTests.cs) | `AnalyticsServiceTests` | 169 |
| [`Observability/AuditChainVerificationTests.cs`](../../tests/Servora.Tests.Unit/Observability/AuditChainVerificationTests.cs) | `AuditChainVerificationTests` | 153 |
| [`Observability/AuditHashTests.cs`](../../tests/Servora.Tests.Unit/Observability/AuditHashTests.cs) | `AuditHashTests` | 27 |
| [`Observability/DiskSpaceHealthCheckTests.cs`](../../tests/Servora.Tests.Unit/Observability/DiskSpaceHealthCheckTests.cs) | `DiskSpaceHealthCheckTests` | 21 |
| [`Observability/FakeClock.cs`](../../tests/Servora.Tests.Unit/Observability/FakeClock.cs) | `FakeClock` | 15 |
| [`Observability/LoggingAdminServiceTests.cs`](../../tests/Servora.Tests.Unit/Observability/LoggingAdminServiceTests.cs) | `LoggingAdminServiceTests` | 140 |
| [`Observability/LogLevelSwitchTests.cs`](../../tests/Servora.Tests.Unit/Observability/LogLevelSwitchTests.cs) | `LogLevelSwitchTests` | 163 |
| [`Observability/ReportEngineTests.cs`](../../tests/Servora.Tests.Unit/Observability/ReportEngineTests.cs) | `ReportEngineTests` | 170 |
| [`Observability/ReportServiceTests.cs`](../../tests/Servora.Tests.Unit/Observability/ReportServiceTests.cs) | `ReportServiceTests` | 156 |
| [`Observability/RequestMetricsCollectorTests.cs`](../../tests/Servora.Tests.Unit/Observability/RequestMetricsCollectorTests.cs) | `RequestMetricsCollectorTests` | 86 |
| [`Observability/SecretRedactorTests.cs`](../../tests/Servora.Tests.Unit/Observability/SecretRedactorTests.cs) | `SecretRedactorTests` | 54 |
| [`Observability/SqliteTestDatabase.cs`](../../tests/Servora.Tests.Unit/Observability/SqliteTestDatabase.cs) | `SqliteTestDatabase` | 37 |
| [`Observability/TestCurrentUser.cs`](../../tests/Servora.Tests.Unit/Observability/TestCurrentUser.cs) | `TestCurrentUser` | 39 |
| [`Observability/TestPermissionService.cs`](../../tests/Servora.Tests.Unit/Observability/TestPermissionService.cs) | `TestPermissionService` | 32 |
| [`Persistence/Migrations/DataResetTests.cs`](../../tests/Servora.Tests.Unit/Persistence/Migrations/DataResetTests.cs) | `DataResetTests` | 79 |
| [`Persistence/Migrations/MigrationTestProviders.cs`](../../tests/Servora.Tests.Unit/Persistence/Migrations/MigrationTestProviders.cs) | `MigrationTestProviders` | 62 |
| [`Persistence/Migrations/ProviderMigrationTests.cs`](../../tests/Servora.Tests.Unit/Persistence/Migrations/ProviderMigrationTests.cs) | `ProviderMigrationTests` | 68 |
| [`Persistence/Migrations/SetupSchemaTests.cs`](../../tests/Servora.Tests.Unit/Persistence/Migrations/SetupSchemaTests.cs) | `SetupSchemaTests` | 48 |
| [`Persistence/Migrations/SqliteMigrationApplyTests.cs`](../../tests/Servora.Tests.Unit/Persistence/Migrations/SqliteMigrationApplyTests.cs) | `SqliteMigrationApplyTests` | 114 |
| [`Persistence/Migrations/StartupMigrationTests.cs`](../../tests/Servora.Tests.Unit/Persistence/Migrations/StartupMigrationTests.cs) | `StartupMigrationTests` | 82 |
| [`Persistence/Migrations/StartupTestHost.cs`](../../tests/Servora.Tests.Unit/Persistence/Migrations/StartupTestHost.cs) | `StartupTestHost` | 87 |
| [`Platform/BusinessRuleTests.cs`](../../tests/Servora.Tests.Unit/Platform/BusinessRuleTests.cs) | `BusinessRuleTests` | 177 |
| [`Platform/ConditionEvaluatorTests.cs`](../../tests/Servora.Tests.Unit/Platform/ConditionEvaluatorTests.cs) | `ConditionEvaluatorTests` | 245 |
| [`Platform/ConditionExpressionTests.cs`](../../tests/Servora.Tests.Unit/Platform/ConditionExpressionTests.cs) | `ConditionExpressionTests` | 178 |
| [`Platform/NotificationTests.cs`](../../tests/Servora.Tests.Unit/Platform/NotificationTests.cs) | `NotificationTests` | 150 |
| [`Platform/PlatformTestHost.cs`](../../tests/Servora.Tests.Unit/Platform/PlatformTestHost.cs) | `PlatformTestHost` | 150 |
| [`Platform/RecordServiceTests.cs`](../../tests/Servora.Tests.Unit/Platform/RecordServiceTests.cs) | `RecordServiceTests` | 299 |
| [`Platform/ReflectionTableRegistryTests.cs`](../../tests/Servora.Tests.Unit/Platform/ReflectionTableRegistryTests.cs) | `ReflectionTableRegistryTests` | 27 |
| [`Platform/SlaEngineTests.cs`](../../tests/Servora.Tests.Unit/Platform/SlaEngineTests.cs) | `SlaEngineTests` | 164 |
| [`Platform/SlaScheduleTests.cs`](../../tests/Servora.Tests.Unit/Platform/SlaScheduleTests.cs) | `SlaScheduleTests` | 99 |
| [`Platform/TableLayoutTests.cs`](../../tests/Servora.Tests.Unit/Platform/TableLayoutTests.cs) | `TableLayoutTests` | 108 |
| [`Platform/TestAuditService.cs`](../../tests/Servora.Tests.Unit/Platform/TestAuditService.cs) | `TestAuditService` | 19 |
| [`Platform/TestClock.cs`](../../tests/Servora.Tests.Unit/Platform/TestClock.cs) | `TestClock` | 14 |
| [`Platform/TestCurrentUser.cs`](../../tests/Servora.Tests.Unit/Platform/TestCurrentUser.cs) | `TestCurrentUser` | 39 |
| [`Platform/TestDbContextFactory.cs`](../../tests/Servora.Tests.Unit/Platform/TestDbContextFactory.cs) | `TestDbContextFactory` | 31 |
| [`Platform/TestEmailSender.cs`](../../tests/Servora.Tests.Unit/Platform/TestEmailSender.cs) | `TestEmailSender` | 19 |
| [`Platform/TestEventPublisher.cs`](../../tests/Servora.Tests.Unit/Platform/TestEventPublisher.cs) | `TestEventPublisher` | 19 |
| [`Platform/TestIdentity.cs`](../../tests/Servora.Tests.Unit/Platform/TestIdentity.cs) | `TestIdentity` | 26 |
| [`Portal/PortalActorAwareUser.cs`](../../tests/Servora.Tests.Unit/Portal/PortalActorAwareUser.cs) | `PortalActorAwareUser` | 45 |
| [`Portal/PortalAnnouncementTests.cs`](../../tests/Servora.Tests.Unit/Portal/PortalAnnouncementTests.cs) | `PortalAnnouncementTests` | 73 |
| [`Portal/PortalIncidentTests.cs`](../../tests/Servora.Tests.Unit/Portal/PortalIncidentTests.cs) | `PortalIncidentTests` | 214 |
| [`Portal/PortalKnowledgeTests.cs`](../../tests/Servora.Tests.Unit/Portal/PortalKnowledgeTests.cs) | `PortalKnowledgeTests` | 80 |
| [`Portal/PortalLandingPolicyTests.cs`](../../tests/Servora.Tests.Unit/Portal/PortalLandingPolicyTests.cs) | `PortalLandingPolicyTests` | 36 |
| [`Portal/PortalLogicTests.cs`](../../tests/Servora.Tests.Unit/Portal/PortalLogicTests.cs) | `PortalLogicTests` | 85 |
| [`Portal/PortalRequestTests.cs`](../../tests/Servora.Tests.Unit/Portal/PortalRequestTests.cs) | `PortalRequestTests` | 152 |
| [`Portal/PortalSettingsTests.cs`](../../tests/Servora.Tests.Unit/Portal/PortalSettingsTests.cs) | `PortalSettingsTests` | 187 |
| [`Portal/PortalTestAudit.cs`](../../tests/Servora.Tests.Unit/Portal/PortalTestAudit.cs) | `PortalTestAudit` | 18 |
| [`Portal/PortalTestClock.cs`](../../tests/Servora.Tests.Unit/Portal/PortalTestClock.cs) | `PortalTestClock` | 11 |
| [`Portal/PortalTestHost.cs`](../../tests/Servora.Tests.Unit/Portal/PortalTestHost.cs) | `PortalTestHost` | 214 |
| [`Portal/PortalTestPaths.cs`](../../tests/Servora.Tests.Unit/Portal/PortalTestPaths.cs) | `PortalTestPaths` | 44 |
| [`Portal/PortalTestUser.cs`](../../tests/Servora.Tests.Unit/Portal/PortalTestUser.cs) | `PortalTestUser` | 52 |
| [`Security/PermissionCatalogTests.cs`](../../tests/Servora.Tests.Unit/Security/PermissionCatalogTests.cs) | `PermissionCatalogTests` | 52 |
| [`Security/PermissionMatcherTests.cs`](../../tests/Servora.Tests.Unit/Security/PermissionMatcherTests.cs) | `PermissionMatcherTests` | 36 |
| [`ServiceManagement/ApprovalEngineTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/ApprovalEngineTests.cs) | `ApprovalEngineTests` | 144 |
| [`ServiceManagement/ApprovalPolicyEvaluatorTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/ApprovalPolicyEvaluatorTests.cs) | `ApprovalPolicyEvaluatorTests` | 52 |
| [`ServiceManagement/CatalogOrderFlowTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/CatalogOrderFlowTests.cs) | `CatalogOrderFlowTests` | 189 |
| [`ServiceManagement/CatalogTaskEventHandlerTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/CatalogTaskEventHandlerTests.cs) | `CatalogTaskEventHandlerTests` | 114 |
| [`ServiceManagement/CatalogVariableValidatorTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/CatalogVariableValidatorTests.cs) | `CatalogVariableValidatorTests` | 93 |
| [`ServiceManagement/ChangeLifecycleTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/ChangeLifecycleTests.cs) | `ChangeLifecycleTests` | 157 |
| [`ServiceManagement/ChangeSavingHookTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/ChangeSavingHookTests.cs) | `ChangeSavingHookTests` | 115 |
| [`ServiceManagement/ChangeStateMachineTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/ChangeStateMachineTests.cs) | `ChangeStateMachineTests` | 98 |
| [`ServiceManagement/FakeCurrentUser.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/FakeCurrentUser.cs) | `FakeCurrentUser` | 52 |
| [`ServiceManagement/RequestStateCalculatorTests.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/RequestStateCalculatorTests.cs) | `RequestStateCalculatorTests` | 29 |
| [`ServiceManagement/ServiceManagementTestHost.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/ServiceManagementTestHost.cs) | `ServiceManagementTestHost` | 116 |
| [`ServiceManagement/TestAuditService.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/TestAuditService.cs) | `TestAuditService` | 18 |
| [`ServiceManagement/TestClock.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/TestClock.cs) | `TestClock` | 11 |
| [`ServiceManagement/TestDatabase.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/TestDatabase.cs) | `TestDatabase` | 33 |
| [`ServiceManagement/TestEmailSender.cs`](../../tests/Servora.Tests.Unit/ServiceManagement/TestEmailSender.cs) | `TestEmailSender` | 18 |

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
