<!-- copit:generated:start – dieser Block wird von Copit neu erzeugt -->
# Servora.Domain

[← Architektur](README.md) · Pfad [`src/Servora.Domain`](../../src/Servora.Domain) · csproj · C# · 160 Dateien · 5 429 Zeilen

## Abhängigkeiten

- **genutzt von:** [Servora.Application](servora-application.md), [Servora.Tests.Unit](servora-tests-unit.md)

**Namespaces:** `Servora.Domain.Activity`, `Servora.Domain.Ai`, `Servora.Domain.Analytics`, `Servora.Domain.Api`, `Servora.Domain.Approvals`, `Servora.Domain.Assets`, `Servora.Domain.Automation`, `Servora.Domain.Backup`, `Servora.Domain.BusinessRules`, `Servora.Domain.Catalog`, `Servora.Domain.Changes`, `Servora.Domain.Cmdb`, `Servora.Domain.Common`, `Servora.Domain.Configuration`, `Servora.Domain.Identity`, `Servora.Domain.Integration`, `Servora.Domain.Itsm`, `Servora.Domain.Knowledge`, `Servora.Domain.Mcp`, `Servora.Domain.Notifications`

## Dateien

| Datei | Typen / Exporte | Zeilen |
|---|---|---|
| [`Activity/ActivityEntry.cs`](../../src/Servora.Domain/Activity/ActivityEntry.cs) | `ActivityEntry` | 37 |
| [`Activity/ActivityType.cs`](../../src/Servora.Domain/Activity/ActivityType.cs) | `ActivityType` | 18 |
| [`Activity/Attachment.cs`](../../src/Servora.Domain/Activity/Attachment.cs) | `Attachment` | 38 |
| [`Ai/AiAgentSetting.cs`](../../src/Servora.Domain/Ai/AiAgentSetting.cs) | `AiAgentSetting` | 14 |
| [`Ai/AiConversation.cs`](../../src/Servora.Domain/Ai/AiConversation.cs) | `AiConversation` | 21 |
| [`Ai/AiMessage.cs`](../../src/Servora.Domain/Ai/AiMessage.cs) | `AiMessage` | 35 |
| [`Ai/AiMessageRole.cs`](../../src/Servora.Domain/Ai/AiMessageRole.cs) | `AiMessageRole` | 12 |
| [`Ai/AiProviderConfig.cs`](../../src/Servora.Domain/Ai/AiProviderConfig.cs) | `AiProviderConfig` | 59 |
| [`Ai/AiProviderKind.cs`](../../src/Servora.Domain/Ai/AiProviderKind.cs) | `AiProviderKind` | 15 |
| [`Ai/AiToolCall.cs`](../../src/Servora.Domain/Ai/AiToolCall.cs) | `AiToolCall` | 53 |
| [`Ai/AiToolCallStatus.cs`](../../src/Servora.Domain/Ai/AiToolCallStatus.cs) | `AiToolCallStatus` | 24 |
| [`Analytics/DashboardPin.cs`](../../src/Servora.Domain/Analytics/DashboardPin.cs) | `DashboardPin` | 24 |
| [`Analytics/ReportAggregate.cs`](../../src/Servora.Domain/Analytics/ReportAggregate.cs) | `ReportAggregate` | 21 |
| [`Analytics/ReportChartType.cs`](../../src/Servora.Domain/Analytics/ReportChartType.cs) | `ReportChartType` | 24 |
| [`Analytics/ReportDateInterval.cs`](../../src/Servora.Domain/Analytics/ReportDateInterval.cs) | `ReportDateInterval` | 21 |
| [`Analytics/ReportDefinition.cs`](../../src/Servora.Domain/Analytics/ReportDefinition.cs) | `ReportDefinition` | 58 |
| [`Analytics/ReportVisibility.cs`](../../src/Servora.Domain/Analytics/ReportVisibility.cs) | `ReportVisibility` | 15 |
| [`Api/ApiKey.cs`](../../src/Servora.Domain/Api/ApiKey.cs) | `ApiKey` | 64 |
| [`Api/ApiKeyUsageDay.cs`](../../src/Servora.Domain/Api/ApiKeyUsageDay.cs) | `ApiKeyUsageDay` | 20 |
| [`Approvals/Approval.cs`](../../src/Servora.Domain/Approvals/Approval.cs) | `Approval` | 65 |
| [`Approvals/ApprovalMode.cs`](../../src/Servora.Domain/Approvals/ApprovalMode.cs) | `ApprovalMode` | 12 |
| [`Approvals/ApprovalRecordState.cs`](../../src/Servora.Domain/Approvals/ApprovalRecordState.cs) | `ApprovalRecordState` | 21 |
| [`Approvals/ApprovalStatus.cs`](../../src/Servora.Domain/Approvals/ApprovalStatus.cs) | `ApprovalStatus` | 21 |
| [`Assets/Asset.cs`](../../src/Servora.Domain/Assets/Asset.cs) | `Asset` | 77 |
| [`Assets/AssetCategory.cs`](../../src/Servora.Domain/Assets/AssetCategory.cs) | `AssetCategory` | 15 |
| [`Assets/AssetLifecycle.cs`](../../src/Servora.Domain/Assets/AssetLifecycle.cs) | `AssetLifecycle` | 46 |
| [`Assets/AssetState.cs`](../../src/Servora.Domain/Assets/AssetState.cs) | `AssetState` | 21 |
| [`Automation/Flow.cs`](../../src/Servora.Domain/Automation/Flow.cs) | `Flow` | 69 |
| [`Automation/FlowRun.cs`](../../src/Servora.Domain/Automation/FlowRun.cs) | `FlowRun` | 83 |
| [`Automation/FlowRunStatus.cs`](../../src/Servora.Domain/Automation/FlowRunStatus.cs) | `FlowRunStatus` | 24 |
| [`Automation/FlowRunStep.cs`](../../src/Servora.Domain/Automation/FlowRunStep.cs) | `FlowRunStep` | 50 |
| [`Automation/FlowStepStatus.cs`](../../src/Servora.Domain/Automation/FlowStepStatus.cs) | `FlowStepStatus` | 21 |
| [`Automation/FlowTriggerType.cs`](../../src/Servora.Domain/Automation/FlowTriggerType.cs) | `FlowTriggerType` | 27 |
| [`Backup/BackupFrequency.cs`](../../src/Servora.Domain/Backup/BackupFrequency.cs) | `BackupFrequency` | 15 |
| [`Backup/BackupKind.cs`](../../src/Servora.Domain/Backup/BackupKind.cs) | `BackupKind` | 21 |
| [`Backup/BackupRetentionItem.cs`](../../src/Servora.Domain/Backup/BackupRetentionItem.cs) | `BackupRetentionItem` | 8 |
| [`Backup/BackupRetentionPlanner.cs`](../../src/Servora.Domain/Backup/BackupRetentionPlanner.cs) | `BackupRetentionPlanner` | 55 |
| [`Backup/BackupSchedule.cs`](../../src/Servora.Domain/Backup/BackupSchedule.cs) | `BackupSchedule` | 130 |
| [`Backup/BackupScheduleAction.cs`](../../src/Servora.Domain/Backup/BackupScheduleAction.cs) | `BackupScheduleAction` | 15 |
| [`Backup/BackupScheduleCalculator.cs`](../../src/Servora.Domain/Backup/BackupScheduleCalculator.cs) | `BackupScheduleCalculator` | 105 |
| [`Backup/BackupScheduleDecision.cs`](../../src/Servora.Domain/Backup/BackupScheduleDecision.cs) | `BackupScheduleDecision` | 9 |
| [`Backup/BackupSchedulePlanner.cs`](../../src/Servora.Domain/Backup/BackupSchedulePlanner.cs) | `BackupSchedulePlanner` | 51 |
| [`BusinessRules/BusinessRule.cs`](../../src/Servora.Domain/BusinessRules/BusinessRule.cs) | `BusinessRule` | 44 |
| [`BusinessRules/BusinessRuleTiming.cs`](../../src/Servora.Domain/BusinessRules/BusinessRuleTiming.cs) | `BusinessRuleTiming` | 12 |
| [`Catalog/CatalogBillingType.cs`](../../src/Servora.Domain/Catalog/CatalogBillingType.cs) | `CatalogBillingType` | 12 |
| [`Catalog/CatalogCategory.cs`](../../src/Servora.Domain/Catalog/CatalogCategory.cs) | `CatalogCategory` | 24 |
| [`Catalog/CatalogFavorite.cs`](../../src/Servora.Domain/Catalog/CatalogFavorite.cs) | `CatalogFavorite` | 19 |
| [`Catalog/CatalogItem.cs`](../../src/Servora.Domain/Catalog/CatalogItem.cs) | `CatalogItem` | 109 |
| [`Catalog/CatalogSection.cs`](../../src/Servora.Domain/Catalog/CatalogSection.cs) | `CatalogSection` | 25 |
| [`Catalog/CatalogTables.cs`](../../src/Servora.Domain/Catalog/CatalogTables.cs) | `CatalogTables` | 30 |
| [`Catalog/CatalogTask.cs`](../../src/Servora.Domain/Catalog/CatalogTask.cs) | `CatalogTask` | 27 |
| [`Catalog/CatalogTaskState.cs`](../../src/Servora.Domain/Catalog/CatalogTaskState.cs) | `CatalogTaskState` | 18 |
| [`Catalog/CatalogVariable.cs`](../../src/Servora.Domain/Catalog/CatalogVariable.cs) | `CatalogVariable` | 60 |
| [`Catalog/CatalogVariableType.cs`](../../src/Servora.Domain/Catalog/CatalogVariableType.cs) | `CatalogVariableType` | 27 |
| [`Catalog/Request.cs`](../../src/Servora.Domain/Catalog/Request.cs) | `Request` | 20 |
| [`Catalog/RequestItem.cs`](../../src/Servora.Domain/Catalog/RequestItem.cs) | `RequestItem` | 50 |
| [`Catalog/RequestItemState.cs`](../../src/Servora.Domain/Catalog/RequestItemState.cs) | `RequestItemState` | 21 |
| [`Catalog/RequestState.cs`](../../src/Servora.Domain/Catalog/RequestState.cs) | `RequestState` | 21 |
| [`Changes/ChangeCloseCode.cs`](../../src/Servora.Domain/Changes/ChangeCloseCode.cs) | `ChangeCloseCode` | 15 |
| [`Changes/ChangeRequest.cs`](../../src/Servora.Domain/Changes/ChangeRequest.cs) | `ChangeRequest` | 77 |
| [`Changes/ChangeRisk.cs`](../../src/Servora.Domain/Changes/ChangeRisk.cs) | `ChangeRisk` | 18 |
| [`Changes/ChangeState.cs`](../../src/Servora.Domain/Changes/ChangeState.cs) | `ChangeState` | 30 |
| [`Changes/ChangeTables.cs`](../../src/Servora.Domain/Changes/ChangeTables.cs) | `ChangeTables` | 18 |
| [`Changes/ChangeTask.cs`](../../src/Servora.Domain/Changes/ChangeTask.cs) | `ChangeTask` | 29 |
| [`Changes/ChangeTaskState.cs`](../../src/Servora.Domain/Changes/ChangeTaskState.cs) | `ChangeTaskState` | 18 |
| [`Changes/ChangeType.cs`](../../src/Servora.Domain/Changes/ChangeType.cs) | `ChangeType` | 15 |
| [`Cmdb/CiAttributeDefinition.cs`](../../src/Servora.Domain/Cmdb/CiAttributeDefinition.cs) | `CiAttributeDefinition` | 27 |
| [`Cmdb/CiAttributeType.cs`](../../src/Servora.Domain/Cmdb/CiAttributeType.cs) | `CiAttributeType` | 24 |
| [`Cmdb/CiClass.cs`](../../src/Servora.Domain/Cmdb/CiClass.cs) | `CiClass` | 40 |
| [`Cmdb/CiRelationship.cs`](../../src/Servora.Domain/Cmdb/CiRelationship.cs) | `CiRelationship` | 23 |
| [`Cmdb/CiRelationshipType.cs`](../../src/Servora.Domain/Cmdb/CiRelationshipType.cs) | `CiRelationshipType` | 24 |
| [`Cmdb/CiRelationshipTypes.cs`](../../src/Servora.Domain/Cmdb/CiRelationshipTypes.cs) | `CiRelationshipTypes` | 32 |
| [`Cmdb/CmdbTables.cs`](../../src/Servora.Domain/Cmdb/CmdbTables.cs) | `CmdbTables` | 12 |
| [`Cmdb/ConfigurationItem.cs`](../../src/Servora.Domain/Cmdb/ConfigurationItem.cs) | `ConfigurationItem` | 65 |
| [`Cmdb/OperationalStatus.cs`](../../src/Servora.Domain/Cmdb/OperationalStatus.cs) | `OperationalStatus` | 21 |
| [`Common/AuditableEntity.cs`](../../src/Servora.Domain/Common/AuditableEntity.cs) | `AuditableEntity` | 26 |
| [`Common/Entity.cs`](../../src/Servora.Domain/Common/Entity.cs) | `Entity` | 12 |
| [`Common/IDynamicTableRecord.cs`](../../src/Servora.Domain/Common/IDynamicTableRecord.cs) | `IDynamicTableRecord` | 16 |
| [`Common/IHasCustomFields.cs`](../../src/Servora.Domain/Common/IHasCustomFields.cs) | `IHasCustomFields` | 12 |
| [`Common/NotExposedAttribute.cs`](../../src/Servora.Domain/Common/NotExposedAttribute.cs) | `NotExposedAttribute` | 9 |
| [`Common/RecordTableAttribute.cs`](../../src/Servora.Domain/Common/RecordTableAttribute.cs) | `RecordTableAttribute` | 31 |
| [`Common/ReferenceAttribute.cs`](../../src/Servora.Domain/Common/ReferenceAttribute.cs) | `ReferenceAttribute` | 14 |
| [`Common/TableNames.cs`](../../src/Servora.Domain/Common/TableNames.cs) | `TableNames` | 47 |
| [`Configuration/OutboundEmail.cs`](../../src/Servora.Domain/Configuration/OutboundEmail.cs) | `OutboundEmail` | 48 |
| [`Configuration/OutboundEmailStatus.cs`](../../src/Servora.Domain/Configuration/OutboundEmailStatus.cs) | `OutboundEmailStatus` | 18 |
| [`Configuration/StoredSecret.cs`](../../src/Servora.Domain/Configuration/StoredSecret.cs) | `StoredSecret` | 25 |
| [`Configuration/SystemSetting.cs`](../../src/Servora.Domain/Configuration/SystemSetting.cs) | `SystemSetting` | 29 |
| [`Identity/DirectoryGroupMapping.cs`](../../src/Servora.Domain/Identity/DirectoryGroupMapping.cs) | `DirectoryGroupMapping` | 32 |
| [`Identity/DirectorySyncRun.cs`](../../src/Servora.Domain/Identity/DirectorySyncRun.cs) | `DirectorySyncRun` | 44 |
| [`Identity/DirectorySyncStatus.cs`](../../src/Servora.Domain/Identity/DirectorySyncStatus.cs) | `DirectorySyncStatus` | 18 |
| [`Identity/DirectorySyncTrigger.cs`](../../src/Servora.Domain/Identity/DirectorySyncTrigger.cs) | `DirectorySyncTrigger` | 12 |
| [`Identity/Group.cs`](../../src/Servora.Domain/Identity/Group.cs) | `Group` | 50 |
| [`Identity/GroupMember.cs`](../../src/Servora.Domain/Identity/GroupMember.cs) | `GroupMember` | 23 |
| [`Identity/GroupRole.cs`](../../src/Servora.Domain/Identity/GroupRole.cs) | `GroupRole` | 17 |
| [`Identity/GroupType.cs`](../../src/Servora.Domain/Identity/GroupType.cs) | `GroupType` | 15 |
| [`Identity/Role.cs`](../../src/Servora.Domain/Identity/Role.cs) | `Role` | 30 |
| [`Identity/RolePermission.cs`](../../src/Servora.Domain/Identity/RolePermission.cs) | `RolePermission` | 16 |
| [`Identity/User.cs`](../../src/Servora.Domain/Identity/User.cs) | `User` | 103 |
| [`Identity/UserRole.cs`](../../src/Servora.Domain/Identity/UserRole.cs) | `UserRole` | 23 |
| [`Identity/UserSource.cs`](../../src/Servora.Domain/Identity/UserSource.cs) | `UserSource` | 18 |
| [`Integration/DataSource.cs`](../../src/Servora.Domain/Integration/DataSource.cs) | `DataSource` | 59 |
| [`Integration/DataSourceAuthType.cs`](../../src/Servora.Domain/Integration/DataSourceAuthType.cs) | `DataSourceAuthType` | 21 |
| [`Integration/DataSourceEndpoint.cs`](../../src/Servora.Domain/Integration/DataSourceEndpoint.cs) | `DataSourceEndpoint` | 41 |
| [`Integration/DataSourceExecutionLog.cs`](../../src/Servora.Domain/Integration/DataSourceExecutionLog.cs) | `DataSourceExecutionLog` | 53 |
| [`Integration/ImportRow.cs`](../../src/Servora.Domain/Integration/ImportRow.cs) | `ImportRow` | 26 |
| [`Integration/ImportRowStatus.cs`](../../src/Servora.Domain/Integration/ImportRowStatus.cs) | `ImportRowStatus` | 21 |
| [`Integration/ImportRun.cs`](../../src/Servora.Domain/Integration/ImportRun.cs) | `ImportRun` | 44 |
| [`Integration/ImportRunStatus.cs`](../../src/Servora.Domain/Integration/ImportRunStatus.cs) | `ImportRunStatus` | 18 |
| [`Integration/ImportSet.cs`](../../src/Servora.Domain/Integration/ImportSet.cs) | `ImportSet` | 56 |
| [`Integration/ImportSourceType.cs`](../../src/Servora.Domain/Integration/ImportSourceType.cs) | `ImportSourceType` | 12 |
| [`Integration/NetworkAllowListEntry.cs`](../../src/Servora.Domain/Integration/NetworkAllowListEntry.cs) | `NetworkAllowListEntry` | 20 |
| [`Itsm/ContactChannel.cs`](../../src/Servora.Domain/Itsm/ContactChannel.cs) | `ContactChannel` | 21 |
| [`Itsm/Impact.cs`](../../src/Servora.Domain/Itsm/Impact.cs) | `Impact` | 15 |
| [`Itsm/Incident.cs`](../../src/Servora.Domain/Itsm/Incident.cs) | `Incident` | 68 |
| [`Itsm/IncidentCategory.cs`](../../src/Servora.Domain/Itsm/IncidentCategory.cs) | `IncidentCategory` | 29 |
| [`Itsm/IncidentResolutionCode.cs`](../../src/Servora.Domain/Itsm/IncidentResolutionCode.cs) | `IncidentResolutionCode` | 27 |
| [`Itsm/IncidentState.cs`](../../src/Servora.Domain/Itsm/IncidentState.cs) | `IncidentState` | 24 |
| [`Itsm/IncidentStateMachine.cs`](../../src/Servora.Domain/Itsm/IncidentStateMachine.cs) | `IncidentStateMachine` | 100 |
| [`Itsm/ItsmLabels.cs`](../../src/Servora.Domain/Itsm/ItsmLabels.cs) | `ItsmLabels` | 121 |
| [`Itsm/OnHoldReason.cs`](../../src/Servora.Domain/Itsm/OnHoldReason.cs) | `OnHoldReason` | 18 |
| [`Itsm/Priority.cs`](../../src/Servora.Domain/Itsm/Priority.cs) | `Priority` | 21 |
| [`Itsm/PriorityMatrix.cs`](../../src/Servora.Domain/Itsm/PriorityMatrix.cs) | `PriorityMatrix` | 22 |
| [`Itsm/Problem.cs`](../../src/Servora.Domain/Itsm/Problem.cs) | `Problem` | 47 |
| [`Itsm/ProblemResolutionCode.cs`](../../src/Servora.Domain/Itsm/ProblemResolutionCode.cs) | `ProblemResolutionCode` | 15 |
| [`Itsm/ProblemState.cs`](../../src/Servora.Domain/Itsm/ProblemState.cs) | `ProblemState` | 27 |
| [`Itsm/ProblemStateMachine.cs`](../../src/Servora.Domain/Itsm/ProblemStateMachine.cs) | `ProblemStateMachine` | 104 |
| [`Itsm/TaskRecord.cs`](../../src/Servora.Domain/Itsm/TaskRecord.cs) | `TaskRecord` | 70 |
| [`Itsm/Urgency.cs`](../../src/Servora.Domain/Itsm/Urgency.cs) | `Urgency` | 15 |
| [`Knowledge/KnowledgeArticle.cs`](../../src/Servora.Domain/Knowledge/KnowledgeArticle.cs) | `KnowledgeArticle` | 76 |
| [`Knowledge/KnowledgeArticleCi.cs`](../../src/Servora.Domain/Knowledge/KnowledgeArticleCi.cs) | `KnowledgeArticleCi` | 16 |
| [`Knowledge/KnowledgeArticleState.cs`](../../src/Servora.Domain/Knowledge/KnowledgeArticleState.cs) | `KnowledgeArticleState` | 18 |
| [`Knowledge/KnowledgeArticleVersion.cs`](../../src/Servora.Domain/Knowledge/KnowledgeArticleVersion.cs) | `KnowledgeArticleVersion` | 36 |
| [`Knowledge/KnowledgeBase.cs`](../../src/Servora.Domain/Knowledge/KnowledgeBase.cs) | `KnowledgeBase` | 28 |
| [`Knowledge/KnowledgeCategory.cs`](../../src/Servora.Domain/Knowledge/KnowledgeCategory.cs) | `KnowledgeCategory` | 28 |
| [`Knowledge/KnowledgeFeedback.cs`](../../src/Servora.Domain/Knowledge/KnowledgeFeedback.cs) | `KnowledgeFeedback` | 25 |
| [`Knowledge/KnowledgeTables.cs`](../../src/Servora.Domain/Knowledge/KnowledgeTables.cs) | `KnowledgeTables` | 21 |
| [`Knowledge/KnowledgeWorkflow.cs`](../../src/Servora.Domain/Knowledge/KnowledgeWorkflow.cs) | `KnowledgeWorkflow` | 68 |
| [`Knowledge/KnowledgeWorkflowAction.cs`](../../src/Servora.Domain/Knowledge/KnowledgeWorkflowAction.cs) | `KnowledgeWorkflowAction` | 21 |
| [`Mcp/McpInvocation.cs`](../../src/Servora.Domain/Mcp/McpInvocation.cs) | `McpInvocation` | 38 |
| [`Mcp/McpInvocationOutcome.cs`](../../src/Servora.Domain/Mcp/McpInvocationOutcome.cs) | `McpInvocationOutcome` | 21 |
| [`Mcp/McpToolSetting.cs`](../../src/Servora.Domain/Mcp/McpToolSetting.cs) | `McpToolSetting` | 14 |
| [`Notifications/InAppNotification.cs`](../../src/Servora.Domain/Notifications/InAppNotification.cs) | `InAppNotification` | 32 |
| [`Notifications/NotificationDefinition.cs`](../../src/Servora.Domain/Notifications/NotificationDefinition.cs) | `NotificationDefinition` | 65 |
| [`Notifications/NotificationTemplate.cs`](../../src/Servora.Domain/Notifications/NotificationTemplate.cs) | `NotificationTemplate` | 23 |
| [`Observability/AuditEvent.cs`](../../src/Servora.Domain/Observability/AuditEvent.cs) | `AuditEvent` | 65 |
| [`Observability/AuditOutcome.cs`](../../src/Servora.Domain/Observability/AuditOutcome.cs) | `AuditOutcome` | 15 |
| [`Platform/CustomField.cs`](../../src/Servora.Domain/Platform/CustomField.cs) | `CustomField` | 44 |
| [`Platform/CustomFieldType.cs`](../../src/Servora.Domain/Platform/CustomFieldType.cs) | `CustomFieldType` | 48 |
| [`Platform/CustomRecord.cs`](../../src/Servora.Domain/Platform/CustomRecord.cs) | `CustomRecord` | 62 |
| [`Platform/CustomTable.cs`](../../src/Servora.Domain/Platform/CustomTable.cs) | `CustomTable` | 35 |
| [`Platform/NumberSequence.cs`](../../src/Servora.Domain/Platform/NumberSequence.cs) | `NumberSequence` | 23 |
| [`Platform/RecordFieldValue.cs`](../../src/Servora.Domain/Platform/RecordFieldValue.cs) | `RecordFieldValue` | 32 |
| [`Platform/TableLayout.cs`](../../src/Servora.Domain/Platform/TableLayout.cs) | `TableLayout` | 17 |
| [`Portal/PortalAnnouncement.cs`](../../src/Servora.Domain/Portal/PortalAnnouncement.cs) | `PortalAnnouncement` | 51 |
| [`Portal/PortalAnnouncementKind.cs`](../../src/Servora.Domain/Portal/PortalAnnouncementKind.cs) | `PortalAnnouncementKind` | 18 |
| [`Portal/PortalTables.cs`](../../src/Servora.Domain/Portal/PortalTables.cs) | `PortalTables` | 9 |
| [`Sla/SlaDefinition.cs`](../../src/Servora.Domain/Sla/SlaDefinition.cs) | `SlaDefinition` | 56 |
| [`Sla/SlaScheduleType.cs`](../../src/Servora.Domain/Sla/SlaScheduleType.cs) | `SlaScheduleType` | 12 |
| [`Sla/SlaStage.cs`](../../src/Servora.Domain/Sla/SlaStage.cs) | `SlaStage` | 18 |
| [`Sla/TaskSla.cs`](../../src/Servora.Domain/Sla/TaskSla.cs) | `TaskSla` | 50 |

## Änderungen

- 08.11.2026 [`698569cb`](https://github.com/flattifabi/Servora/commit/698569cb22f3d34463465bdf914c56181b248656) P-1: Self-service portal and catalog redesign – flattinger.fabian
- 08.11.2026 [`88feccff`](https://github.com/flattifabi/Servora/commit/88feccff9364fe73263bec5e8d822ae900a0cdaa) P-1: Self-service portal and catalog redesign – flattinger.fabian
- 07.11.2026 [`21be876b`](https://github.com/flattifabi/Servora/commit/21be876b5334b362e04acd45ca22778949ac2957) T-11: Self-service portal – flattinger.fabian
- 07.11.2026 [`4c0f31a4`](https://github.com/flattifabi/Servora/commit/4c0f31a44ae3c74cbdf0c3eebdc477b68ed930ab) T-11: Self-service portal – flattinger.fabian
- 07.11.2026 [`271c30b4`](https://github.com/flattifabi/Servora/commit/271c30b40c05c09a64b4ab4b0176b7751d658699) T-15: Backup & Restore, automatic migrations hardening – flattinger.fabian
- 07.11.2026 [`7a9d15c2`](https://github.com/flattifabi/Servora/commit/7a9d15c2b2eafe42c926ec49185ab7bb7ae4a5b6) T-15: Backup & Restore, automatic migrations hardening – flattinger.fabian
- 07.11.2026 [`0dc4ece8`](https://github.com/flattifabi/Servora/commit/0dc4ece871e4bbcaff5271e94a3c5b6971a395df) T-08: Automation & Integration - Flow Designer, engine, scheduler, SSRF-safe REST data sources, import sets – flattinger.fabian
- 07.11.2026 [`8c433505`](https://github.com/flattifabi/Servora/commit/8c433505d7d06e03c33cba9202ef2785e08f7dd2) T-08: Automation & Integration - Flow Designer, engine, scheduler, SSRF-safe REST data sources, import sets – flattinger.fabian
<!-- copit:generated:end -->

## Zweck

_Wofür ist dieses Modul da? – wird vom Doku-Agent ergänzt oder von Hand gepflegt._

## Wichtige Abläufe

_–_
