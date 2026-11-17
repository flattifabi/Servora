<!-- copit:generated:start – dieser Block wird von Copit neu erzeugt -->
# Servora.Web

[← Architektur](README.md) · Pfad [`src/Servora.Web`](../../src/Servora.Web) · csproj · C# · 114 Dateien · 5 770 Zeilen

## Abhängigkeiten

- **nutzt:** [Servora.Infrastructure](servora-infrastructure.md), [Servora.Persistence.Sqlite](servora-persistence-sqlite.md), [Servora.Persistence.SqlServer](servora-persistence-sqlserver.md), [Servora.Persistence.PostgreSql](servora-persistence-postgresql.md)
- **genutzt von:** [Servora.Tests.Unit](servora-tests-unit.md)
- **Pakete:** `Microsoft.Extensions.Hosting.WindowsServices`, `Microsoft.AspNetCore.Authentication.Negotiate`, `Microsoft.AspNetCore.OpenApi`, `Microsoft.EntityFrameworkCore.Design`

**Namespaces:** `Servora.Web.Api`, `Servora.Web.Backup`, `Servora.Web.Components.Ai`, `Servora.Web.Components.Analytics`, `Servora.Web.Components.Api`, `Servora.Web.Components.Automation`, `Servora.Web.Components.Backup`, `Servora.Web.Components.Configuration`, `Servora.Web.Components.KnowledgeCmdb`, `Servora.Web.Components.Layout`, `Servora.Web.Components.Observability`, `Servora.Web.Components.Pages.Setup`, `Servora.Web.Components.Platform`, `Servora.Web.Components.Portal`, `Servora.Web.Components.ServiceManagement`, `Servora.Web.Components.UI`, `Servora.Web.Components.UI.Charts`, `Servora.Web.Endpoints`, `Servora.Web.Mcp`, `Servora.Web.Modules`

## Dateien

| Datei | Typen / Exporte | Zeilen |
|---|---|---|
| [`Api/ApiCorrelationMiddleware.cs`](../../src/Servora.Web/Api/ApiCorrelationMiddleware.cs) | `ApiCorrelationMiddleware` | 61 |
| [`Api/ApiCredentialReader.cs`](../../src/Servora.Web/Api/ApiCredentialReader.cs) | `ApiCredentialReader` | 37 |
| [`Api/ApiKeyAuthenticationDefaults.cs`](../../src/Servora.Web/Api/ApiKeyAuthenticationDefaults.cs) | `ApiKeyAuthenticationDefaults` | 27 |
| [`Api/ApiKeyAuthenticationHandler.cs`](../../src/Servora.Web/Api/ApiKeyAuthenticationHandler.cs) | `ApiKeyAuthenticationHandler` | 101 |
| [`Api/ApiKeyAuthenticationOptions.cs`](../../src/Servora.Web/Api/ApiKeyAuthenticationOptions.cs) | `ApiKeyAuthenticationOptions` | 11 |
| [`Api/ApiPagedResponse.cs`](../../src/Servora.Web/Api/ApiPagedResponse.cs) | `ApiPagedResponse` | 11 |
| [`Api/ApiPipelineStartupFilter.cs`](../../src/Servora.Web/Api/ApiPipelineStartupFilter.cs) | `ApiPipelineStartupFilter` | 13 |
| [`Api/ApiProblemWriter.cs`](../../src/Servora.Web/Api/ApiProblemWriter.cs) | `ApiProblemWriter` | 81 |
| [`Api/ApiRateLimiting.cs`](../../src/Servora.Web/Api/ApiRateLimiting.cs) | `ApiRateLimiting` | 75 |
| [`Api/ApiResults.cs`](../../src/Servora.Web/Api/ApiResults.cs) | `ApiResults` | 63 |
| [`Api/ApiSchemeSelector.cs`](../../src/Servora.Web/Api/ApiSchemeSelector.cs) | `ApiSchemeSelector` | 40 |
| [`Api/HealthResponse.cs`](../../src/Servora.Web/Api/HealthResponse.cs) | `HealthResponse` | 9 |
| [`Api/MeResponse.cs`](../../src/Servora.Web/Api/MeResponse.cs) | `MeResponse` | 12 |
| [`Api/ServoraOpenApiDocumentTransformer.cs`](../../src/Servora.Web/Api/ServoraOpenApiDocumentTransformer.cs) | `ServoraOpenApiDocumentTransformer` | 51 |
| [`Backup/WindowsServiceApplicationRestarter.cs`](../../src/Servora.Web/Backup/WindowsServiceApplicationRestarter.cs) | `WindowsServiceApplicationRestarter` | 30 |
| [`Components/Ai/AiTextBlock.cs`](../../src/Servora.Web/Components/Ai/AiTextBlock.cs) | `AiTextBlock` | 98 |
| [`Components/Analytics/ChartAdapters.cs`](../../src/Servora.Web/Components/Analytics/ChartAdapters.cs) | `ChartAdapters` | 86 |
| [`Components/Api/ApiOperation.cs`](../../src/Servora.Web/Components/Api/ApiOperation.cs) | `ApiOperation` | 42 |
| [`Components/Api/ApiOperationParameter.cs`](../../src/Servora.Web/Components/Api/ApiOperationParameter.cs) | `ApiOperationParameter` | 10 |
| [`Components/Api/ApiOperationResponse.cs`](../../src/Servora.Web/Components/Api/ApiOperationResponse.cs) | `ApiOperationResponse` | 9 |
| [`Components/Api/ApiTryResult.cs`](../../src/Servora.Web/Components/Api/ApiTryResult.cs) | `ApiTryResult` | 11 |
| [`Components/Api/OpenApiOperationReader.cs`](../../src/Servora.Web/Components/Api/OpenApiOperationReader.cs) | `OpenApiOperationReader` | 158 |
| [`Components/Automation/FlowUi.cs`](../../src/Servora.Web/Components/Automation/FlowUi.cs) | `FlowUi` | 249 |
| [`Components/Automation/KeyValueRow.cs`](../../src/Servora.Web/Components/Automation/KeyValueRow.cs) | `KeyValueRow` | 12 |
| [`Components/Automation/StepInsertPoint.cs`](../../src/Servora.Web/Components/Automation/StepInsertPoint.cs) | `StepInsertPoint` | 9 |
| [`Components/Backup/BackupDisplay.cs`](../../src/Servora.Web/Components/Backup/BackupDisplay.cs) | `BackupDisplay` | 104 |
| [`Components/Configuration/AccentSwatches.cs`](../../src/Servora.Web/Components/Configuration/AccentSwatches.cs) | `AccentSwatches` | 24 |
| [`Components/KnowledgeCmdb/CiColor.cs`](../../src/Servora.Web/Components/KnowledgeCmdb/CiColor.cs) | `CiColor` | 44 |
| [`Components/KnowledgeCmdb/GraphColumn.cs`](../../src/Servora.Web/Components/KnowledgeCmdb/GraphColumn.cs) | `GraphColumn` | 8 |
| [`Components/KnowledgeCmdb/GraphEdgeGeometry.cs`](../../src/Servora.Web/Components/KnowledgeCmdb/GraphEdgeGeometry.cs) | `GraphEdgeGeometry` | 9 |
| [`Components/KnowledgeCmdb/GraphLayoutMode.cs`](../../src/Servora.Web/Components/KnowledgeCmdb/GraphLayoutMode.cs) | `GraphLayoutMode` | 12 |
| [`Components/KnowledgeCmdb/GraphRing.cs`](../../src/Servora.Web/Components/KnowledgeCmdb/GraphRing.cs) | `GraphRing` | 8 |
| [`Components/KnowledgeCmdb/HighlightSegment.cs`](../../src/Servora.Web/Components/KnowledgeCmdb/HighlightSegment.cs) | `HighlightSegment` | 7 |
| [`Components/KnowledgeCmdb/SearchHighlighter.cs`](../../src/Servora.Web/Components/KnowledgeCmdb/SearchHighlighter.cs) | `SearchHighlighter` | 46 |
| [`Components/Layout/PaletteItem.cs`](../../src/Servora.Web/Components/Layout/PaletteItem.cs) | `PaletteItem` | 11 |
| [`Components/Observability/LogOverrideRow.cs`](../../src/Servora.Web/Components/Observability/LogOverrideRow.cs) | `LogOverrideRow` | 14 |
| [`Components/Pages/Ai/Assistant.razor.js`](../../src/Servora.Web/Components/Pages/Ai/Assistant.razor.js) | `registerComposer`, `resetComposer`, `scrollToBottom` | 28 |
| [`Components/Pages/Api/ApiExplorer.razor.js`](../../src/Servora.Web/Components/Pages/Api/ApiExplorer.razor.js) | `fetchText`, `send` | 44 |
| [`Components/Pages/Knowledge/KnowledgeEditor.razor.js`](../../src/Servora.Web/Components/Pages/Knowledge/KnowledgeEditor.razor.js) | `wrap`, `insertBlock` | 30 |
| [`Components/Pages/Setup/SetupWizardStep.cs`](../../src/Servora.Web/Components/Pages/Setup/SetupWizardStep.cs) | `SetupWizardStep` | 21 |
| [`Components/Platform/ChoiceRow.cs`](../../src/Servora.Web/Components/Platform/ChoiceRow.cs) | `ChoiceRow` | 12 |
| [`Components/Platform/FieldValueFormatter.cs`](../../src/Servora.Web/Components/Platform/FieldValueFormatter.cs) | `FieldValueFormatter` | 104 |
| [`Components/Platform/RecordRow.cs`](../../src/Servora.Web/Components/Platform/RecordRow.cs) | `RecordRow` | 12 |
| [`Components/Portal/PortalChoice.cs`](../../src/Servora.Web/Components/Portal/PortalChoice.cs) | `PortalChoice` | 11 |
| [`Components/Portal/PortalFormat.cs`](../../src/Servora.Web/Components/Portal/PortalFormat.cs) | `PortalFormat` | 159 |
| [`Components/Portal/PortalNavLink.cs`](../../src/Servora.Web/Components/Portal/PortalNavLink.cs) | `PortalNavLink` | 8 |
| [`Components/Portal/PortalOrderSection.cs`](../../src/Servora.Web/Components/Portal/PortalOrderSection.cs) | `PortalOrderSection` | 41 |
| [`Components/ServiceManagement/CatalogTaskForm.cs`](../../src/Servora.Web/Components/ServiceManagement/CatalogTaskForm.cs) | `CatalogTaskForm` | 23 |
| [`Components/ServiceManagement/SmLabels.cs`](../../src/Servora.Web/Components/ServiceManagement/SmLabels.cs) | `SmLabels` | 224 |
| [`Components/UI/Charts/ChartPalette.cs`](../../src/Servora.Web/Components/UI/Charts/ChartPalette.cs) | `ChartPalette` | 18 |
| [`Components/UI/Charts/ChartSeries.cs`](../../src/Servora.Web/Components/UI/Charts/ChartSeries.cs) | `ChartSeries` | 8 |
| [`Components/UI/Charts/ChartSlice.cs`](../../src/Servora.Web/Components/UI/Charts/ChartSlice.cs) | `ChartSlice` | 8 |
| [`Components/UI/Charts/SvgText.cs`](../../src/Servora.Web/Components/UI/Charts/SvgText.cs) | `SvgText` | 46 |
| [`Components/UI/IconPaths.cs`](../../src/Servora.Web/Components/UI/IconPaths.cs) | `IconPaths` | 158 |
| [`Components/UI/TabItem.cs`](../../src/Servora.Web/Components/UI/TabItem.cs) | `TabItem` | 9 |
| [`Endpoints/ApiMcpAiEndpoints.cs`](../../src/Servora.Web/Endpoints/ApiMcpAiEndpoints.cs) | `ApiMcpAiEndpoints` | 113 |
| [`Endpoints/AttachmentEndpoints.cs`](../../src/Servora.Web/Endpoints/AttachmentEndpoints.cs) | `AttachmentEndpoints` | 31 |
| [`Endpoints/AuthEndpoints.cs`](../../src/Servora.Web/Endpoints/AuthEndpoints.cs) | `AuthEndpoints` | 115 |
| [`Endpoints/AutomationEndpoints.cs`](../../src/Servora.Web/Endpoints/AutomationEndpoints.cs) | `AutomationEndpoints` | 66 |
| [`Endpoints/BackupEndpoints.cs`](../../src/Servora.Web/Endpoints/BackupEndpoints.cs) | `BackupEndpoints` | 128 |
| [`Endpoints/ConfigurationEndpoints.cs`](../../src/Servora.Web/Endpoints/ConfigurationEndpoints.cs) | `ConfigurationEndpoints` | 35 |
| [`Endpoints/EndpointRegistration.cs`](../../src/Servora.Web/Endpoints/EndpointRegistration.cs) | `EndpointRegistration` | 27 |
| [`Endpoints/IdentityEndpoints.cs`](../../src/Servora.Web/Endpoints/IdentityEndpoints.cs) | `IdentityEndpoints` | 96 |
| [`Endpoints/ItsmEndpoints.cs`](../../src/Servora.Web/Endpoints/ItsmEndpoints.cs) | `ItsmEndpoints` | 15 |
| [`Endpoints/KnowledgeCmdbEndpoints.cs`](../../src/Servora.Web/Endpoints/KnowledgeCmdbEndpoints.cs) | `KnowledgeCmdbEndpoints` | 60 |
| [`Endpoints/ObservabilityEndpoints.cs`](../../src/Servora.Web/Endpoints/ObservabilityEndpoints.cs) | `ObservabilityEndpoints` | 118 |
| [`Endpoints/PlatformEndpoints.cs`](../../src/Servora.Web/Endpoints/PlatformEndpoints.cs) | `PlatformEndpoints` | 283 |
| [`Endpoints/PortalEndpoints.cs`](../../src/Servora.Web/Endpoints/PortalEndpoints.cs) | `PortalEndpoints` | 84 |
| [`Endpoints/ServiceManagementEndpoints.cs`](../../src/Servora.Web/Endpoints/ServiceManagementEndpoints.cs) | `ServiceManagementEndpoints` | 15 |
| [`Mcp/McpHttpEndpoint.cs`](../../src/Servora.Web/Mcp/McpHttpEndpoint.cs) | `McpHttpEndpoint` | 102 |
| [`Modules/ApiMcpAiWebModule.cs`](../../src/Servora.Web/Modules/ApiMcpAiWebModule.cs) | `ApiMcpAiWebModule` | 57 |
| [`Modules/AutomationWebModule.cs`](../../src/Servora.Web/Modules/AutomationWebModule.cs) | `AutomationWebModule` | 25 |
| [`Modules/BackupWebModule.cs`](../../src/Servora.Web/Modules/BackupWebModule.cs) | `BackupWebModule` | 20 |
| [`Modules/ConfigurationWebModule.cs`](../../src/Servora.Web/Modules/ConfigurationWebModule.cs) | `ConfigurationWebModule` | 21 |
| [`Modules/IdentityWebModule.cs`](../../src/Servora.Web/Modules/IdentityWebModule.cs) | `IdentityWebModule` | 49 |
| [`Modules/ItsmWebModule.cs`](../../src/Servora.Web/Modules/ItsmWebModule.cs) | `ItsmWebModule` | 15 |
| [`Modules/KnowledgeCmdbWebModule.cs`](../../src/Servora.Web/Modules/KnowledgeCmdbWebModule.cs) | `KnowledgeCmdbWebModule` | 15 |
| [`Modules/ObservabilityWebModule.cs`](../../src/Servora.Web/Modules/ObservabilityWebModule.cs) | `ObservabilityWebModule` | 34 |
| [`Modules/PlatformWebModule.cs`](../../src/Servora.Web/Modules/PlatformWebModule.cs) | `PlatformWebModule` | 15 |
| [`Modules/PortalWebModule.cs`](../../src/Servora.Web/Modules/PortalWebModule.cs) | `PortalWebModule` | 15 |
| [`Modules/ServiceManagementWebModule.cs`](../../src/Servora.Web/Modules/ServiceManagementWebModule.cs) | `ServiceManagementWebModule` | 15 |
| [`Modules/WebModuleRegistration.cs`](../../src/Servora.Web/Modules/WebModuleRegistration.cs) | `WebModuleRegistration` | 25 |
| [`Navigation/NavEntry.cs`](../../src/Servora.Web/Navigation/NavEntry.cs) | `NavEntry` | 10 |
| [`Navigation/NavigationCatalog.cs`](../../src/Servora.Web/Navigation/NavigationCatalog.cs) | `NavigationCatalog` | 90 |
| [`Navigation/NavSection.cs`](../../src/Servora.Web/Navigation/NavSection.cs) | `NavSection` | 7 |
| [`Observability/CorrelationIdMiddleware.cs`](../../src/Servora.Web/Observability/CorrelationIdMiddleware.cs) | `CorrelationIdMiddleware` | 45 |
| [`Observability/HealthJsonResponseWriter.cs`](../../src/Servora.Web/Observability/HealthJsonResponseWriter.cs) | `HealthJsonResponseWriter` | 66 |
| [`Observability/ObservabilityStartupFilter.cs`](../../src/Servora.Web/Observability/ObservabilityStartupFilter.cs) | `ObservabilityStartupFilter` | 18 |
| [`Observability/RequestMetricsMiddleware.cs`](../../src/Servora.Web/Observability/RequestMetricsMiddleware.cs) | `RequestMetricsMiddleware` | 60 |
| [`Program.cs`](../../src/Servora.Web/Program.cs) | `Program` | 207 |
| [`Security/ApiAwareCookieRedirects.cs`](../../src/Servora.Web/Security/ApiAwareCookieRedirects.cs) | `ApiAwareCookieRedirects` | 44 |
| [`Security/InstanceCookieNames.cs`](../../src/Servora.Web/Security/InstanceCookieNames.cs) | `InstanceCookieNames` | 60 |
| [`Security/MustChangePasswordMiddleware.cs`](../../src/Servora.Web/Security/MustChangePasswordMiddleware.cs) | `MustChangePasswordMiddleware` | 45 |
| [`Security/PermissionAuthorizationHandler.cs`](../../src/Servora.Web/Security/PermissionAuthorizationHandler.cs) | `PermissionAuthorizationHandler` | 49 |
| [`Security/PermissionPolicy.cs`](../../src/Servora.Web/Security/PermissionPolicy.cs) | `PermissionPolicy` | 14 |
| [`Security/PermissionPolicyProvider.cs`](../../src/Servora.Web/Security/PermissionPolicyProvider.cs) | `PermissionPolicyProvider` | 33 |
| [`Security/PermissionRequirement.cs`](../../src/Servora.Web/Security/PermissionRequirement.cs) | `PermissionRequirement` | 12 |
| [`Security/RequirePermissionAttribute.cs`](../../src/Servora.Web/Security/RequirePermissionAttribute.cs) | `RequirePermissionAttribute` | 16 |
| [`Security/RevalidatingAuthenticationStateProvider.cs`](../../src/Servora.Web/Security/RevalidatingAuthenticationStateProvider.cs) | `RevalidatingAuthenticationStateProvider` | 26 |
| [`Security/SecurityHeadersMiddleware.cs`](../../src/Servora.Web/Security/SecurityHeadersMiddleware.cs) | `SecurityHeadersMiddleware` | 31 |
| [`Security/SecurityStampValidator.cs`](../../src/Servora.Web/Security/SecurityStampValidator.cs) | `SecurityStampValidator` | 53 |
| [`Security/UserCircuitHandler.cs`](../../src/Servora.Web/Security/UserCircuitHandler.cs) | `UserCircuitHandler` | 41 |
| [`Security/UserPrincipalFactory.cs`](../../src/Servora.Web/Security/UserPrincipalFactory.cs) | `UserPrincipalFactory` | 40 |
| [`Security/UserThemeCookie.cs`](../../src/Servora.Web/Security/UserThemeCookie.cs) | `UserThemeCookie` | 72 |
| [`Services/BrandingState.cs`](../../src/Servora.Web/Services/BrandingState.cs) | `BrandingState` | 125 |
| [`Services/ToastLevel.cs`](../../src/Servora.Web/Services/ToastLevel.cs) | `ToastLevel` | 18 |
| [`Services/ToastMessage.cs`](../../src/Servora.Web/Services/ToastMessage.cs) | `ToastMessage` | 9 |
| [`Services/ToastService.cs`](../../src/Servora.Web/Services/ToastService.cs) | `ToastService` | 79 |
| [`Services/UiStateService.cs`](../../src/Servora.Web/Services/UiStateService.cs) | `UiStateService` | 51 |
| [`Setup/SetupCircuitHandler.cs`](../../src/Servora.Web/Setup/SetupCircuitHandler.cs) | `SetupCircuitHandler` | 24 |
| [`Setup/SetupGuardMiddleware.cs`](../../src/Servora.Web/Setup/SetupGuardMiddleware.cs) | `SetupGuardMiddleware` | 51 |
| [`Setup/SetupSession.cs`](../../src/Servora.Web/Setup/SetupSession.cs) | `SetupSession` | 147 |
| [`Setup/SetupState.cs`](../../src/Servora.Web/Setup/SetupState.cs) | `SetupState` | 18 |
| [`wwwroot/js/servora.js`](../../src/Servora.Web/wwwroot/js/servora.js) |  | 58 |

## Änderungen

- 08.11.2026 [`7e3fe5fa`](https://github.com/flattifabi/Servora/commit/7e3fe5fa113399c29e427692ad9e7e615e3c1e0e) Start without sample data and add Reset data with a backup first – flattinger.fabian
- 08.11.2026 [`61cad4e0`](https://github.com/flattifabi/Servora/commit/61cad4e095bbd001626e4d041f3bea1221480660) Portal: search scrolls under the header, announcements follow the brand colour – flattinger.fabian
- 08.11.2026 [`0efcd6fd`](https://github.com/flattifabi/Servora/commit/0efcd6fd0caa08f03430ae69937deef90acea7ba) Design: green only as accent (light sidebar, neutral hero, warm illustration) – flattinger.fabian
- 08.11.2026 [`868a63cf`](https://github.com/flattifabi/Servora/commit/868a63cfc43206170d19f22144fb9a247b4a38b1) Design: green only as accent (light sidebar, neutral hero, warm illustration) – flattinger.fabian
- 08.11.2026 [`698569cb`](https://github.com/flattifabi/Servora/commit/698569cb22f3d34463465bdf914c56181b248656) P-1: Self-service portal and catalog redesign – flattinger.fabian
- 08.11.2026 [`88feccff`](https://github.com/flattifabi/Servora/commit/88feccff9364fe73263bec5e8d822ae900a0cdaa) P-1: Self-service portal and catalog redesign – flattinger.fabian
- 08.11.2026 [`d653e760`](https://github.com/flattifabi/Servora/commit/d653e760d0f6b77dd4da28a0dd6499fd602aa624) D-1: Design system redesign (light, calm, brand-derived palette) – flattinger.fabian
- 08.11.2026 [`2a38c444`](https://github.com/flattifabi/Servora/commit/2a38c4447837b729f6b182fa54f81bc2601729b3) D-1: Design system redesign (light, calm, brand-derived palette) – flattinger.fabian
<!-- copit:generated:end -->

## Zweck

_Wofür ist dieses Modul da? – wird vom Doku-Agent ergänzt oder von Hand gepflegt._

## Wichtige Abläufe

_–_
