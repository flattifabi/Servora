<!-- copit:generated:start – dieser Block wird von Copit neu erzeugt -->
# Servora.Application

[← Architektur](README.md) · Pfad [`src/Servora.Application`](../../src/Servora.Application) · csproj · C# · 788 Dateien · 56 515 Zeilen

## Abhängigkeiten

- **nutzt:** [Servora.Domain](servora-domain.md)
- **genutzt von:** [Servora.Tests.Unit](servora-tests-unit.md), [Servora.Infrastructure](servora-infrastructure.md)
- **Pakete:** `Microsoft.EntityFrameworkCore`

**Namespaces:** `Servora.Application.Activity`, `Servora.Application.Ai`, `Servora.Application.Ai.Agents`, `Servora.Application.Analytics`, `Servora.Application.Api`, `Servora.Application.Approvals`, `Servora.Application.Assets`, `Servora.Application.Automation`, `Servora.Application.Automation.Actions`, `Servora.Application.Automation.Engine`, `Servora.Application.Automation.Model`, `Servora.Application.Automation.Scheduling`, `Servora.Application.Automation.Services`, `Servora.Application.Automation.Templates`, `Servora.Application.Backup`, `Servora.Application.BusinessRules`, `Servora.Application.Catalog`, `Servora.Application.Changes`, `Servora.Application.Cmdb`, `Servora.Application.Cmdb.Graph`

## Dateien

| Datei | Typen / Exporte | Zeilen |
|---|---|---|
| [`Activity/ActivityService.cs`](../../src/Servora.Application/Activity/ActivityService.cs) | `ActivityService` | 83 |
| [`Activity/IActivityService.cs`](../../src/Servora.Application/Activity/IActivityService.cs) | `IActivityService` | 34 |
| [`Activity/IAttachmentService.cs`](../../src/Servora.Application/Activity/IAttachmentService.cs) | `IAttachmentService` | 41 |
| [`Ai/Agents/AiAgentBase.cs`](../../src/Servora.Application/Ai/Agents/AiAgentBase.cs) | `AiAgentBase` | 52 |
| [`Ai/Agents/AutomationAgent.cs`](../../src/Servora.Application/Ai/Agents/AutomationAgent.cs) | `AutomationAgent` | 40 |
| [`Ai/Agents/KnowledgeAgent.cs`](../../src/Servora.Application/Ai/Agents/KnowledgeAgent.cs) | `KnowledgeAgent` | 41 |
| [`Ai/Agents/RecordAgent.cs`](../../src/Servora.Application/Ai/Agents/RecordAgent.cs) | `RecordAgent` | 65 |
| [`Ai/Agents/TriageAgent.cs`](../../src/Servora.Application/Ai/Agents/TriageAgent.cs) | `TriageAgent` | 39 |
| [`Ai/AiActionRequest.cs`](../../src/Servora.Application/Ai/AiActionRequest.cs) | `AiActionRequest` | 14 |
| [`Ai/AiAgentInfo.cs`](../../src/Servora.Application/Ai/AiAgentInfo.cs) | `AiAgentInfo` | 12 |
| [`Ai/AiAgentScope.cs`](../../src/Servora.Application/Ai/AiAgentScope.cs) | `AiAgentScope` | 20 |
| [`Ai/AiAgentToolInfo.cs`](../../src/Servora.Application/Ai/AiAgentToolInfo.cs) | `AiAgentToolInfo` | 8 |
| [`Ai/AiAssistantService.cs`](../../src/Servora.Application/Ai/AiAssistantService.cs) | `AiAssistantService` | 414 |
| [`Ai/AiAssistantStatus.cs`](../../src/Servora.Application/Ai/AiAssistantStatus.cs) | `AiAssistantStatus` | 11 |
| [`Ai/AiChatClient.cs`](../../src/Servora.Application/Ai/AiChatClient.cs) | `AiChatClient` | 18 |
| [`Ai/AiChatMessage.cs`](../../src/Servora.Application/Ai/AiChatMessage.cs) | `AiChatMessage` | 36 |
| [`Ai/AiChatRequest.cs`](../../src/Servora.Application/Ai/AiChatRequest.cs) | `AiChatRequest` | 18 |
| [`Ai/AiChatResponse.cs`](../../src/Servora.Application/Ai/AiChatResponse.cs) | `AiChatResponse` | 10 |
| [`Ai/AiChatRole.cs`](../../src/Servora.Application/Ai/AiChatRole.cs) | `AiChatRole` | 15 |
| [`Ai/AiConfigurationService.cs`](../../src/Servora.Application/Ai/AiConfigurationService.cs) | `AiConfigurationService` | 372 |
| [`Ai/AiConnectionResolver.cs`](../../src/Servora.Application/Ai/AiConnectionResolver.cs) | `AiConnectionResolver` | 48 |
| [`Ai/AiConversationSummary.cs`](../../src/Servora.Application/Ai/AiConversationSummary.cs) | `AiConversationSummary` | 9 |
| [`Ai/AiConversationView.cs`](../../src/Servora.Application/Ai/AiConversationView.cs) | `AiConversationView` | 8 |
| [`Ai/AiHeuristicPlanner.cs`](../../src/Servora.Application/Ai/AiHeuristicPlanner.cs) | `AiHeuristicPlanner` | 28 |
| [`Ai/AiMessageView.cs`](../../src/Servora.Application/Ai/AiMessageView.cs) | `AiMessageView` | 25 |
| [`Ai/AiOrchestrationRequest.cs`](../../src/Servora.Application/Ai/AiOrchestrationRequest.cs) | `AiOrchestrationRequest` | 17 |
| [`Ai/AiOrchestrationResult.cs`](../../src/Servora.Application/Ai/AiOrchestrationResult.cs) | `AiOrchestrationResult` | 10 |
| [`Ai/AiOrchestrator.cs`](../../src/Servora.Application/Ai/AiOrchestrator.cs) | `AiOrchestrator` | 364 |
| [`Ai/AiPermissionIntersection.cs`](../../src/Servora.Application/Ai/AiPermissionIntersection.cs) | `AiPermissionIntersection` | 35 |
| [`Ai/AiProviderConnection.cs`](../../src/Servora.Application/Ai/AiProviderConnection.cs) | `AiProviderConnection` | 51 |
| [`Ai/AiProviderSaveRequest.cs`](../../src/Servora.Application/Ai/AiProviderSaveRequest.cs) | `AiProviderSaveRequest` | 57 |
| [`Ai/AiProviderSummary.cs`](../../src/Servora.Application/Ai/AiProviderSummary.cs) | `AiProviderSummary` | 59 |
| [`Ai/AiProviderTestResult.cs`](../../src/Servora.Application/Ai/AiProviderTestResult.cs) | `AiProviderTestResult` | 9 |
| [`Ai/AiRunAccumulator.cs`](../../src/Servora.Application/Ai/AiRunAccumulator.cs) | `AiRunAccumulator` | 23 |
| [`Ai/AiToolCallRequest.cs`](../../src/Servora.Application/Ai/AiToolCallRequest.cs) | `AiToolCallRequest` | 8 |
| [`Ai/AiToolCallView.cs`](../../src/Servora.Application/Ai/AiToolCallView.cs) | `AiToolCallView` | 29 |
| [`Ai/AiToolDefinition.cs`](../../src/Servora.Application/Ai/AiToolDefinition.cs) | `AiToolDefinition` | 10 |
| [`Ai/AiTraceKinds.cs`](../../src/Servora.Application/Ai/AiTraceKinds.cs) | `AiTraceKinds` | 15 |
| [`Ai/AiTraceStep.cs`](../../src/Servora.Application/Ai/AiTraceStep.cs) | `AiTraceStep` | 25 |
| [`Ai/AiUsageStats.cs`](../../src/Servora.Application/Ai/AiUsageStats.cs) | `AiUsageStats` | 11 |
| [`Ai/IAiAgent.cs`](../../src/Servora.Application/Ai/IAiAgent.cs) | `IAiAgent` | 44 |
| [`Ai/IAiAssistantService.cs`](../../src/Servora.Application/Ai/IAiAssistantService.cs) | `IAiAssistantService` | 51 |
| [`Ai/IAiChatClient.cs`](../../src/Servora.Application/Ai/IAiChatClient.cs) | `IAiChatClient` | 15 |
| [`Ai/IAiConfigurationService.cs`](../../src/Servora.Application/Ai/IAiConfigurationService.cs) | `IAiConfigurationService` | 48 |
| [`Ai/IAiConnectionResolver.cs`](../../src/Servora.Application/Ai/IAiConnectionResolver.cs) | `IAiConnectionResolver` | 17 |
| [`Ai/IAiOrchestrator.cs`](../../src/Servora.Application/Ai/IAiOrchestrator.cs) | `IAiOrchestrator` | 27 |
| [`Ai/IAiProviderClient.cs`](../../src/Servora.Application/Ai/IAiProviderClient.cs) | `IAiProviderClient` | 19 |
| [`Analytics/AnalyticsAvailability.cs`](../../src/Servora.Application/Analytics/AnalyticsAvailability.cs) | `AnalyticsAvailability` | 18 |
| [`Analytics/AnalyticsChart.cs`](../../src/Servora.Application/Analytics/AnalyticsChart.cs) | `AnalyticsChart` | 52 |
| [`Analytics/AnalyticsChartKeys.cs`](../../src/Servora.Application/Analytics/AnalyticsChartKeys.cs) | `AnalyticsChartKeys` | 42 |
| [`Analytics/AnalyticsKpi.cs`](../../src/Servora.Application/Analytics/AnalyticsKpi.cs) | `AnalyticsKpi` | 25 |
| [`Analytics/AnalyticsSeries.cs`](../../src/Servora.Application/Analytics/AnalyticsSeries.cs) | `AnalyticsSeries` | 8 |
| [`Analytics/AnalyticsService.cs`](../../src/Servora.Application/Analytics/AnalyticsService.cs) | `AnalyticsService` | 504 |
| [`Analytics/AnalyticsSlice.cs`](../../src/Servora.Application/Analytics/AnalyticsSlice.cs) | `AnalyticsSlice` | 8 |
| [`Analytics/ConditionSupport.cs`](../../src/Servora.Application/Analytics/ConditionSupport.cs) | `ConditionSupport` | 30 |
| [`Analytics/EntityQuery.cs`](../../src/Servora.Application/Analytics/EntityQuery.cs) | `EntityQuery` | 190 |
| [`Analytics/ExecutiveDashboard.cs`](../../src/Servora.Application/Analytics/ExecutiveDashboard.cs) | `ExecutiveDashboard` | 24 |
| [`Analytics/IAnalyticsService.cs`](../../src/Servora.Application/Analytics/IAnalyticsService.cs) | `IAnalyticsService` | 18 |
| [`Analytics/IReportService.cs`](../../src/Servora.Application/Analytics/IReportService.cs) | `IReportService` | 77 |
| [`Analytics/PinnedReport.cs`](../../src/Servora.Application/Analytics/PinnedReport.cs) | `PinnedReport` | 9 |
| [`Analytics/ReportAggregator.cs`](../../src/Servora.Application/Analytics/ReportAggregator.cs) | `ReportAggregator` | 113 |
| [`Analytics/ReportEngine.cs`](../../src/Servora.Application/Analytics/ReportEngine.cs) | `ReportEngine` | 258 |
| [`Analytics/ReportGroupAccumulator.cs`](../../src/Servora.Application/Analytics/ReportGroupAccumulator.cs) | `ReportGroupAccumulator` | 67 |
| [`Analytics/ReportGroupKey.cs`](../../src/Servora.Application/Analytics/ReportGroupKey.cs) | `ReportGroupKey` | 8 |
| [`Analytics/ReportKeyFormatter.cs`](../../src/Servora.Application/Analytics/ReportKeyFormatter.cs) | `ReportKeyFormatter` | 113 |
| [`Analytics/ReportListScope.cs`](../../src/Servora.Application/Analytics/ReportListScope.cs) | `ReportListScope` | 15 |
| [`Analytics/ReportProjection.cs`](../../src/Servora.Application/Analytics/ReportProjection.cs) | `ReportProjection` | 15 |
| [`Analytics/ReportResult.cs`](../../src/Servora.Application/Analytics/ReportResult.cs) | `ReportResult` | 50 |
| [`Analytics/ReportRow.cs`](../../src/Servora.Application/Analytics/ReportRow.cs) | `ReportRow` | 9 |
| [`Analytics/ReportSaveRequest.cs`](../../src/Servora.Application/Analytics/ReportSaveRequest.cs) | `ReportSaveRequest` | 13 |
| [`Analytics/ReportService.cs`](../../src/Servora.Application/Analytics/ReportService.cs) | `ReportService` | 395 |
| [`Analytics/ReportSpec.cs`](../../src/Servora.Application/Analytics/ReportSpec.cs) | `ReportSpec` | 51 |
| [`Analytics/ReportSummary.cs`](../../src/Servora.Application/Analytics/ReportSummary.cs) | `ReportSummary` | 39 |
| [`Analytics/ReportTableInfo.cs`](../../src/Servora.Application/Analytics/ReportTableInfo.cs) | `ReportTableInfo` | 10 |
| [`Analytics/ShareableRole.cs`](../../src/Servora.Application/Analytics/ShareableRole.cs) | `ShareableRole` | 7 |
| [`Analytics/TableAccessPolicy.cs`](../../src/Servora.Application/Analytics/TableAccessPolicy.cs) | `TableAccessPolicy` | 79 |
| [`Analytics/TimeBuckets.cs`](../../src/Servora.Application/Analytics/TimeBuckets.cs) | `TimeBuckets` | 75 |
| [`Api/ApiKeyAuthenticationResult.cs`](../../src/Servora.Application/Api/ApiKeyAuthenticationResult.cs) | `ApiKeyAuthenticationResult` | 19 |
| [`Api/ApiKeyAuthenticator.cs`](../../src/Servora.Application/Api/ApiKeyAuthenticator.cs) | `ApiKeyAuthenticator` | 156 |
| [`Api/ApiKeyCreateRequest.cs`](../../src/Servora.Application/Api/ApiKeyCreateRequest.cs) | `ApiKeyCreateRequest` | 30 |
| [`Api/ApiKeyDetails.cs`](../../src/Servora.Application/Api/ApiKeyDetails.cs) | `ApiKeyDetails` | 72 |
| [`Api/ApiKeyIdentity.cs`](../../src/Servora.Application/Api/ApiKeyIdentity.cs) | `ApiKeyIdentity` | 60 |
| [`Api/ApiKeyIpRanges.cs`](../../src/Servora.Application/Api/ApiKeyIpRanges.cs) | `ApiKeyIpRanges` | 120 |
| [`Api/ApiKeyLimits.cs`](../../src/Servora.Application/Api/ApiKeyLimits.cs) | `ApiKeyLimits` | 18 |
| [`Api/ApiKeyRateLimitRegistry.cs`](../../src/Servora.Application/Api/ApiKeyRateLimitRegistry.cs) | `ApiKeyRateLimitRegistry` | 36 |
| [`Api/ApiKeyScopePolicy.cs`](../../src/Servora.Application/Api/ApiKeyScopePolicy.cs) | `ApiKeyScopePolicy` | 87 |
| [`Api/ApiKeySecretResult.cs`](../../src/Servora.Application/Api/ApiKeySecretResult.cs) | `ApiKeySecretResult` | 13 |
| [`Api/ApiKeyService.cs`](../../src/Servora.Application/Api/ApiKeyService.cs) | `ApiKeyService` | 528 |
| [`Api/ApiKeyStats.cs`](../../src/Servora.Application/Api/ApiKeyStats.cs) | `ApiKeyStats` | 11 |
| [`Api/ApiKeyStatus.cs`](../../src/Servora.Application/Api/ApiKeyStatus.cs) | `ApiKeyStatus` | 15 |
| [`Api/ApiKeySummary.cs`](../../src/Servora.Application/Api/ApiKeySummary.cs) | `ApiKeySummary` | 29 |
| [`Api/ApiKeyTokens.cs`](../../src/Servora.Application/Api/ApiKeyTokens.cs) | `ApiKeyTokens` | 125 |
| [`Api/ApiKeyUpdateRequest.cs`](../../src/Servora.Application/Api/ApiKeyUpdateRequest.cs) | `ApiKeyUpdateRequest` | 24 |
| [`Api/ApiKeyUsageBucket.cs`](../../src/Servora.Application/Api/ApiKeyUsageBucket.cs) | `ApiKeyUsageBucket` | 24 |
| [`Api/ApiKeyUsagePoint.cs`](../../src/Servora.Application/Api/ApiKeyUsagePoint.cs) | `ApiKeyUsagePoint` | 8 |
| [`Api/ApiKeyUsageTracker.cs`](../../src/Servora.Application/Api/ApiKeyUsageTracker.cs) | `ApiKeyUsageTracker` | 139 |
| [`Api/GeneratedApiKeyToken.cs`](../../src/Servora.Application/Api/GeneratedApiKeyToken.cs) | `GeneratedApiKeyToken` | 13 |
| [`Api/GrantableScope.cs`](../../src/Servora.Application/Api/GrantableScope.cs) | `GrantableScope` | 8 |
| [`Api/IApiKeyAuthenticator.cs`](../../src/Servora.Application/Api/IApiKeyAuthenticator.cs) | `IApiKeyAuthenticator` | 19 |
| [`Api/IApiKeyService.cs`](../../src/Servora.Application/Api/IApiKeyService.cs) | `IApiKeyService` | 64 |
| [`Api/ParsedApiKeyToken.cs`](../../src/Servora.Application/Api/ParsedApiKeyToken.cs) | `ParsedApiKeyToken` | 12 |
| [`Approvals/ApprovalEngine.cs`](../../src/Servora.Application/Approvals/ApprovalEngine.cs) | `ApprovalEngine` | 377 |
| [`Approvals/ApprovalInboxFilter.cs`](../../src/Servora.Application/Approvals/ApprovalInboxFilter.cs) | `ApprovalInboxFilter` | 18 |
| [`Approvals/ApprovalInboxService.cs`](../../src/Servora.Application/Approvals/ApprovalInboxService.cs) | `ApprovalInboxService` | 184 |
| [`Approvals/ApprovalInboxStats.cs`](../../src/Servora.Application/Approvals/ApprovalInboxStats.cs) | `ApprovalInboxStats` | 9 |
| [`Approvals/ApprovalItem.cs`](../../src/Servora.Application/Approvals/ApprovalItem.cs) | `ApprovalItem` | 65 |
| [`Approvals/ApprovalPolicy.cs`](../../src/Servora.Application/Approvals/ApprovalPolicy.cs) | `ApprovalPolicy` | 12 |
| [`Approvals/ApprovalPolicyEvaluator.cs`](../../src/Servora.Application/Approvals/ApprovalPolicyEvaluator.cs) | `ApprovalPolicyEvaluator` | 82 |
| [`Approvals/ApprovalRecordInfo.cs`](../../src/Servora.Application/Approvals/ApprovalRecordInfo.cs) | `ApprovalRecordInfo` | 8 |
| [`Approvals/ApprovalRequest.cs`](../../src/Servora.Application/Approvals/ApprovalRequest.cs) | `ApprovalRequest` | 17 |
| [`Approvals/ApprovalService.cs`](../../src/Servora.Application/Approvals/ApprovalService.cs) | `ApprovalService` | 74 |
| [`Approvals/ApprovalState.cs`](../../src/Servora.Application/Approvals/ApprovalState.cs) | `ApprovalState` | 21 |
| [`Approvals/ApprovalSummary.cs`](../../src/Servora.Application/Approvals/ApprovalSummary.cs) | `ApprovalSummary` | 9 |
| [`Approvals/ApprovalTablePermissions.cs`](../../src/Servora.Application/Approvals/ApprovalTablePermissions.cs) | `ApprovalTablePermissions` | 30 |
| [`Approvals/IApprovalInboxService.cs`](../../src/Servora.Application/Approvals/IApprovalInboxService.cs) | `IApprovalInboxService` | 44 |
| [`Approvals/IApprovalRecordHandler.cs`](../../src/Servora.Application/Approvals/IApprovalRecordHandler.cs) | `IApprovalRecordHandler` | 33 |
| [`Approvals/IApprovalService.cs`](../../src/Servora.Application/Approvals/IApprovalService.cs) | `IApprovalService` | 40 |
| [`Approvals/ReferenceNameResolver.cs`](../../src/Servora.Application/Approvals/ReferenceNameResolver.cs) | `ReferenceNameResolver` | 62 |
| [`Approvals/ResolvedApprover.cs`](../../src/Servora.Application/Approvals/ResolvedApprover.cs) | `ResolvedApprover` | 7 |
| [`Assets/AssetDetail.cs`](../../src/Servora.Application/Assets/AssetDetail.cs) | `AssetDetail` | 44 |
| [`Assets/AssetDisplay.cs`](../../src/Servora.Application/Assets/AssetDisplay.cs) | `AssetDisplay` | 164 |
| [`Assets/AssetInput.cs`](../../src/Servora.Application/Assets/AssetInput.cs) | `AssetInput` | 65 |
| [`Assets/AssetOverview.cs`](../../src/Servora.Application/Assets/AssetOverview.cs) | `AssetOverview` | 38 |
| [`Assets/AssetQuery.cs`](../../src/Servora.Application/Assets/AssetQuery.cs) | `AssetQuery` | 27 |
| [`Assets/AssetService.cs`](../../src/Servora.Application/Assets/AssetService.cs) | `AssetService` | 451 |
| [`Assets/AssetSummary.cs`](../../src/Servora.Application/Assets/AssetSummary.cs) | `AssetSummary` | 39 |
| [`Assets/IAssetService.cs`](../../src/Servora.Application/Assets/IAssetService.cs) | `IAssetService` | 56 |
| [`Automation/Actions/AddWorkNoteAction.cs`](../../src/Servora.Application/Automation/Actions/AddWorkNoteAction.cs) | `AddWorkNoteAction` | 50 |
| [`Automation/Actions/ApprovalAction.cs`](../../src/Servora.Application/Automation/Actions/ApprovalAction.cs) | `ApprovalAction` | 111 |
| [`Automation/Actions/CallDataSourceAction.cs`](../../src/Servora.Application/Automation/Actions/CallDataSourceAction.cs) | `CallDataSourceAction` | 119 |
| [`Automation/Actions/ConditionAction.cs`](../../src/Servora.Application/Automation/Actions/ConditionAction.cs) | `ConditionAction` | 35 |
| [`Automation/Actions/CreateRecordAction.cs`](../../src/Servora.Application/Automation/Actions/CreateRecordAction.cs) | `CreateRecordAction` | 74 |
| [`Automation/Actions/FlowActionBranch.cs`](../../src/Servora.Application/Automation/Actions/FlowActionBranch.cs) | `FlowActionBranch` | 8 |
| [`Automation/Actions/FlowActionContext.cs`](../../src/Servora.Application/Automation/Actions/FlowActionContext.cs) | `FlowActionContext` | 73 |
| [`Automation/Actions/FlowActionDescriptor.cs`](../../src/Servora.Application/Automation/Actions/FlowActionDescriptor.cs) | `FlowActionDescriptor` | 24 |
| [`Automation/Actions/FlowActionField.cs`](../../src/Servora.Application/Automation/Actions/FlowActionField.cs) | `FlowActionField` | 35 |
| [`Automation/Actions/FlowActionFieldKind.cs`](../../src/Servora.Application/Automation/Actions/FlowActionFieldKind.cs) | `FlowActionFieldKind` | 42 |
| [`Automation/Actions/FlowActionOutcome.cs`](../../src/Servora.Application/Automation/Actions/FlowActionOutcome.cs) | `FlowActionOutcome` | 15 |
| [`Automation/Actions/FlowActionOutput.cs`](../../src/Servora.Application/Automation/Actions/FlowActionOutput.cs) | `FlowActionOutput` | 8 |
| [`Automation/Actions/FlowActionRegistry.cs`](../../src/Servora.Application/Automation/Actions/FlowActionRegistry.cs) | `FlowActionRegistry` | 20 |
| [`Automation/Actions/FlowActionResult.cs`](../../src/Servora.Application/Automation/Actions/FlowActionResult.cs) | `FlowActionResult` | 60 |
| [`Automation/Actions/FlowValues.cs`](../../src/Servora.Application/Automation/Actions/FlowValues.cs) | `FlowValues` | 104 |
| [`Automation/Actions/IFlowAction.cs`](../../src/Servora.Application/Automation/Actions/IFlowAction.cs) | `IFlowAction` | 20 |
| [`Automation/Actions/LogAction.cs`](../../src/Servora.Application/Automation/Actions/LogAction.cs) | `LogAction` | 39 |
| [`Automation/Actions/LookupRecordsAction.cs`](../../src/Servora.Application/Automation/Actions/LookupRecordsAction.cs) | `LookupRecordsAction` | 78 |
| [`Automation/Actions/SendEmailAction.cs`](../../src/Servora.Application/Automation/Actions/SendEmailAction.cs) | `SendEmailAction` | 85 |
| [`Automation/Actions/SetVariableAction.cs`](../../src/Servora.Application/Automation/Actions/SetVariableAction.cs) | `SetVariableAction` | 45 |
| [`Automation/Actions/SubflowAction.cs`](../../src/Servora.Application/Automation/Actions/SubflowAction.cs) | `SubflowAction` | 125 |
| [`Automation/Actions/UpdateRecordAction.cs`](../../src/Servora.Application/Automation/Actions/UpdateRecordAction.cs) | `UpdateRecordAction` | 61 |
| [`Automation/Actions/WaitAction.cs`](../../src/Servora.Application/Automation/Actions/WaitAction.cs) | `WaitAction` | 64 |
| [`Automation/Engine/FlowConditionEvaluator.cs`](../../src/Servora.Application/Automation/Engine/FlowConditionEvaluator.cs) | `FlowConditionEvaluator` | 106 |
| [`Automation/Engine/FlowEngineOptions.cs`](../../src/Servora.Application/Automation/Engine/FlowEngineOptions.cs) | `FlowEngineOptions` | 36 |
| [`Automation/Engine/FlowExecutionState.cs`](../../src/Servora.Application/Automation/Engine/FlowExecutionState.cs) | `FlowExecutionState` | 42 |
| [`Automation/Engine/FlowRedactor.cs`](../../src/Servora.Application/Automation/Engine/FlowRedactor.cs) | `FlowRedactor` | 111 |
| [`Automation/Engine/FlowRunContext.cs`](../../src/Servora.Application/Automation/Engine/FlowRunContext.cs) | `FlowRunContext` | 206 |
| [`Automation/Engine/FlowRunner.cs`](../../src/Servora.Application/Automation/Engine/FlowRunner.cs) | `FlowRunner` | 449 |
| [`Automation/Engine/FlowRunStarter.cs`](../../src/Servora.Application/Automation/Engine/FlowRunStarter.cs) | `FlowRunStarter` | 106 |
| [`Automation/Engine/FlowSegmentOutcome.cs`](../../src/Servora.Application/Automation/Engine/FlowSegmentOutcome.cs) | `FlowSegmentOutcome` | 18 |
| [`Automation/Engine/FlowStartRequest.cs`](../../src/Servora.Application/Automation/Engine/FlowStartRequest.cs) | `FlowStartRequest` | 48 |
| [`Automation/Engine/IFlowRunQueue.cs`](../../src/Servora.Application/Automation/Engine/IFlowRunQueue.cs) | `IFlowRunQueue` | 18 |
| [`Automation/Engine/IFlowRunStarter.cs`](../../src/Servora.Application/Automation/Engine/IFlowRunStarter.cs) | `IFlowRunStarter` | 17 |
| [`Automation/Engine/RecordTriggerHandler.cs`](../../src/Servora.Application/Automation/Engine/RecordTriggerHandler.cs) | `RecordTriggerHandler` | 173 |
| [`Automation/FlowRunSummary.cs`](../../src/Servora.Application/Automation/FlowRunSummary.cs) | `FlowRunSummary` | 12 |
| [`Automation/FlowSummary.cs`](../../src/Servora.Application/Automation/FlowSummary.cs) | `FlowSummary` | 9 |
| [`Automation/IFlowExecutionService.cs`](../../src/Servora.Application/Automation/IFlowExecutionService.cs) | `IFlowExecutionService` | 29 |
| [`Automation/Model/FlowBranchDefinition.cs`](../../src/Servora.Application/Automation/Model/FlowBranchDefinition.cs) | `FlowBranchDefinition` | 15 |
| [`Automation/Model/FlowCondition.cs`](../../src/Servora.Application/Automation/Model/FlowCondition.cs) | `FlowCondition` | 12 |
| [`Automation/Model/FlowConditionOperator.cs`](../../src/Servora.Application/Automation/Model/FlowConditionOperator.cs) | `FlowConditionOperator` | 48 |
| [`Automation/Model/FlowConditionRule.cs`](../../src/Servora.Application/Automation/Model/FlowConditionRule.cs) | `FlowConditionRule` | 15 |
| [`Automation/Model/FlowFieldValue.cs`](../../src/Servora.Application/Automation/Model/FlowFieldValue.cs) | `FlowFieldValue` | 12 |
| [`Automation/Model/FlowInputDefinition.cs`](../../src/Servora.Application/Automation/Model/FlowInputDefinition.cs) | `FlowInputDefinition` | 21 |
| [`Automation/Model/FlowJson.cs`](../../src/Servora.Application/Automation/Model/FlowJson.cs) | `FlowJson` | 105 |
| [`Automation/Model/FlowStepDefinition.cs`](../../src/Servora.Application/Automation/Model/FlowStepDefinition.cs) | `FlowStepDefinition` | 74 |
| [`Automation/Scheduling/CronExpression.cs`](../../src/Servora.Application/Automation/Scheduling/CronExpression.cs) | `CronExpression` | 337 |
| [`Automation/Scheduling/IScheduleService.cs`](../../src/Servora.Application/Automation/Scheduling/IScheduleService.cs) | `IScheduleService` | 35 |
| [`Automation/Scheduling/ScheduleItem.cs`](../../src/Servora.Application/Automation/Scheduling/ScheduleItem.cs) | `ScheduleItem` | 23 |
| [`Automation/Scheduling/ScheduleKind.cs`](../../src/Servora.Application/Automation/Scheduling/ScheduleKind.cs) | `ScheduleKind` | 15 |
| [`Automation/Scheduling/ScheduleProcessor.cs`](../../src/Servora.Application/Automation/Scheduling/ScheduleProcessor.cs) | `ScheduleProcessor` | 225 |
| [`Automation/Scheduling/ScheduleService.cs`](../../src/Servora.Application/Automation/Scheduling/ScheduleService.cs) | `ScheduleService` | 133 |
| [`Automation/Services/FlowCreateRequest.cs`](../../src/Servora.Application/Automation/Services/FlowCreateRequest.cs) | `FlowCreateRequest` | 11 |
| [`Automation/Services/FlowDataPill.cs`](../../src/Servora.Application/Automation/Services/FlowDataPill.cs) | `FlowDataPill` | 12 |
| [`Automation/Services/FlowDataPillBuilder.cs`](../../src/Servora.Application/Automation/Services/FlowDataPillBuilder.cs) | `FlowDataPillBuilder` | 135 |
| [`Automation/Services/FlowDefinitionModel.cs`](../../src/Servora.Application/Automation/Services/FlowDefinitionModel.cs) | `FlowDefinitionModel` | 82 |
| [`Automation/Services/FlowDefinitionValidator.cs`](../../src/Servora.Application/Automation/Services/FlowDefinitionValidator.cs) | `FlowDefinitionValidator` | 203 |
| [`Automation/Services/FlowExecutionService.cs`](../../src/Servora.Application/Automation/Services/FlowExecutionService.cs) | `FlowExecutionService` | 106 |
| [`Automation/Services/FlowInputValidator.cs`](../../src/Servora.Application/Automation/Services/FlowInputValidator.cs) | `FlowInputValidator` | 102 |
| [`Automation/Services/FlowListItem.cs`](../../src/Servora.Application/Automation/Services/FlowListItem.cs) | `FlowListItem` | 39 |
| [`Automation/Services/FlowListQuery.cs`](../../src/Servora.Application/Automation/Services/FlowListQuery.cs) | `FlowListQuery` | 18 |
| [`Automation/Services/FlowOverview.cs`](../../src/Servora.Application/Automation/Services/FlowOverview.cs) | `FlowOverview` | 23 |
| [`Automation/Services/FlowRunDetail.cs`](../../src/Servora.Application/Automation/Services/FlowRunDetail.cs) | `FlowRunDetail` | 23 |
| [`Automation/Services/FlowRunListItem.cs`](../../src/Servora.Application/Automation/Services/FlowRunListItem.cs) | `FlowRunListItem` | 37 |
| [`Automation/Services/FlowRunQuery.cs`](../../src/Servora.Application/Automation/Services/FlowRunQuery.cs) | `FlowRunQuery` | 21 |
| [`Automation/Services/FlowRunService.cs`](../../src/Servora.Application/Automation/Services/FlowRunService.cs) | `FlowRunService` | 209 |
| [`Automation/Services/FlowRunStepItem.cs`](../../src/Servora.Application/Automation/Services/FlowRunStepItem.cs) | `FlowRunStepItem` | 35 |
| [`Automation/Services/FlowSecretNames.cs`](../../src/Servora.Application/Automation/Services/FlowSecretNames.cs) | `FlowSecretNames` | 11 |
| [`Automation/Services/FlowService.cs`](../../src/Servora.Application/Automation/Services/FlowService.cs) | `FlowService` | 578 |
| [`Automation/Services/FlowTestRequest.cs`](../../src/Servora.Application/Automation/Services/FlowTestRequest.cs) | `FlowTestRequest` | 15 |
| [`Automation/Services/FlowWebhookService.cs`](../../src/Servora.Application/Automation/Services/FlowWebhookService.cs) | `FlowWebhookService` | 128 |
| [`Automation/Services/IFlowRunService.cs`](../../src/Servora.Application/Automation/Services/IFlowRunService.cs) | `IFlowRunService` | 32 |
| [`Automation/Services/IFlowService.cs`](../../src/Servora.Application/Automation/Services/IFlowService.cs) | `IFlowService` | 86 |
| [`Automation/Templates/FlowTemplate.cs`](../../src/Servora.Application/Automation/Templates/FlowTemplate.cs) | `FlowTemplate` | 288 |
| [`Backup/BackupConstants.cs`](../../src/Servora.Application/Backup/BackupConstants.cs) | `BackupConstants` | 21 |
| [`Backup/BackupDownload.cs`](../../src/Servora.Application/Backup/BackupDownload.cs) | `BackupDownload` | 8 |
| [`Backup/BackupInfo.cs`](../../src/Servora.Application/Backup/BackupInfo.cs) | `BackupInfo` | 37 |
| [`Backup/BackupIntegrity.cs`](../../src/Servora.Application/Backup/BackupIntegrity.cs) | `BackupIntegrity` | 15 |
| [`Backup/BackupOverview.cs`](../../src/Servora.Application/Backup/BackupOverview.cs) | `BackupOverview` | 31 |
| [`Backup/BackupRestoreCheck.cs`](../../src/Servora.Application/Backup/BackupRestoreCheck.cs) | `BackupRestoreCheck` | 17 |
| [`Backup/BackupRestoreRequestInput.cs`](../../src/Servora.Application/Backup/BackupRestoreRequestInput.cs) | `BackupRestoreRequestInput` | 8 |
| [`Backup/BackupRestoreStatus.cs`](../../src/Servora.Application/Backup/BackupRestoreStatus.cs) | `BackupRestoreStatus` | 9 |
| [`Backup/BackupSettingsUpdate.cs`](../../src/Servora.Application/Backup/BackupSettingsUpdate.cs) | `BackupSettingsUpdate` | 10 |
| [`Backup/BackupSettingsView.cs`](../../src/Servora.Application/Backup/BackupSettingsView.cs) | `BackupSettingsView` | 12 |
| [`Backup/BackupVerificationResult.cs`](../../src/Servora.Application/Backup/BackupVerificationResult.cs) | `BackupVerificationResult` | 10 |
| [`Backup/DatabaseSchemaStatus.cs`](../../src/Servora.Application/Backup/DatabaseSchemaStatus.cs) | `DatabaseSchemaStatus` | 19 |
| [`Backup/IApplicationRestarter.cs`](../../src/Servora.Application/Backup/IApplicationRestarter.cs) | `IApplicationRestarter` | 13 |
| [`Backup/IBackupService.cs`](../../src/Servora.Application/Backup/IBackupService.cs) | `IBackupService` | 82 |
| [`Backup/IDataResetService.cs`](../../src/Servora.Application/Backup/IDataResetService.cs) | `IDataResetService`, `DataResetPreview`, `DataResetArea`, `DataResetResult` | 40 |
| [`BusinessRules/BusinessRuleAction.cs`](../../src/Servora.Application/BusinessRules/BusinessRuleAction.cs) | `BusinessRuleAction` | 21 |
| [`BusinessRules/BusinessRuleActionType.cs`](../../src/Servora.Application/BusinessRules/BusinessRuleActionType.cs) | `BusinessRuleActionType` | 21 |
| [`BusinessRules/BusinessRuleCache.cs`](../../src/Servora.Application/BusinessRules/BusinessRuleCache.cs) | `BusinessRuleCache` | 92 |
| [`BusinessRules/BusinessRuleEventHandler.cs`](../../src/Servora.Application/BusinessRules/BusinessRuleEventHandler.cs) | `BusinessRuleEventHandler` | 145 |
| [`BusinessRules/BusinessRuleModel.cs`](../../src/Servora.Application/BusinessRules/BusinessRuleModel.cs) | `BusinessRuleModel` | 51 |
| [`BusinessRules/BusinessRuleSavingHook.cs`](../../src/Servora.Application/BusinessRules/BusinessRuleSavingHook.cs) | `BusinessRuleSavingHook` | 107 |
| [`BusinessRules/BusinessRuleService.cs`](../../src/Servora.Application/BusinessRules/BusinessRuleService.cs) | `BusinessRuleService` | 316 |
| [`BusinessRules/CompiledBusinessRule.cs`](../../src/Servora.Application/BusinessRules/CompiledBusinessRule.cs) | `CompiledBusinessRule` | 36 |
| [`BusinessRules/IBusinessRuleService.cs`](../../src/Servora.Application/BusinessRules/IBusinessRuleService.cs) | `IBusinessRuleService` | 39 |
| [`Catalog/CatalogAdminService.cs`](../../src/Servora.Application/Catalog/CatalogAdminService.cs) | `CatalogAdminService` | 904 |
| [`Catalog/CatalogAdminStats.cs`](../../src/Servora.Application/Catalog/CatalogAdminStats.cs) | `CatalogAdminStats` | 10 |
| [`Catalog/CatalogCategoryModel.cs`](../../src/Servora.Application/Catalog/CatalogCategoryModel.cs) | `CatalogCategoryModel` | 27 |
| [`Catalog/CatalogChoiceOption.cs`](../../src/Servora.Application/Catalog/CatalogChoiceOption.cs) | `CatalogChoiceOption` | 103 |
| [`Catalog/CatalogFulfillmentEngine.cs`](../../src/Servora.Application/Catalog/CatalogFulfillmentEngine.cs) | `CatalogFulfillmentEngine` | 237 |
| [`Catalog/CatalogHighlight.cs`](../../src/Servora.Application/Catalog/CatalogHighlight.cs) | `CatalogHighlight` | 50 |
| [`Catalog/CatalogImage.cs`](../../src/Servora.Application/Catalog/CatalogImage.cs) | `CatalogImage` | 7 |
| [`Catalog/CatalogItemCard.cs`](../../src/Servora.Application/Catalog/CatalogItemCard.cs) | `CatalogItemCard` | 77 |
| [`Catalog/CatalogItemModel.cs`](../../src/Servora.Application/Catalog/CatalogItemModel.cs) | `CatalogItemModel` | 114 |
| [`Catalog/CatalogItemSummary.cs`](../../src/Servora.Application/Catalog/CatalogItemSummary.cs) | `CatalogItemSummary` | 42 |
| [`Catalog/CatalogOrderForm.cs`](../../src/Servora.Application/Catalog/CatalogOrderForm.cs) | `CatalogOrderForm` | 42 |
| [`Catalog/CatalogOrderService.cs`](../../src/Servora.Application/Catalog/CatalogOrderService.cs) | `CatalogOrderService` | 539 |
| [`Catalog/CatalogPriceCalculator.cs`](../../src/Servora.Application/Catalog/CatalogPriceCalculator.cs) | `CatalogPriceCalculator` | 86 |
| [`Catalog/CatalogPriceLine.cs`](../../src/Servora.Application/Catalog/CatalogPriceLine.cs) | `CatalogPriceLine` | 7 |
| [`Catalog/CatalogPriceQuote.cs`](../../src/Servora.Application/Catalog/CatalogPriceQuote.cs) | `CatalogPriceQuote` | 38 |
| [`Catalog/CatalogPricing.cs`](../../src/Servora.Application/Catalog/CatalogPricing.cs) | `CatalogPricing` | 22 |
| [`Catalog/CatalogSectionModel.cs`](../../src/Servora.Application/Catalog/CatalogSectionModel.cs) | `CatalogSectionModel` | 18 |
| [`Catalog/CatalogTaskEventHandler.cs`](../../src/Servora.Application/Catalog/CatalogTaskEventHandler.cs) | `CatalogTaskEventHandler` | 52 |
| [`Catalog/CatalogTaskListItem.cs`](../../src/Servora.Application/Catalog/CatalogTaskListItem.cs) | `CatalogTaskListItem` | 57 |
| [`Catalog/CatalogTaskUpdate.cs`](../../src/Servora.Application/Catalog/CatalogTaskUpdate.cs) | `CatalogTaskUpdate` | 12 |
| [`Catalog/CatalogVariableDefinition.cs`](../../src/Servora.Application/Catalog/CatalogVariableDefinition.cs) | `CatalogVariableDefinition` | 89 |
| [`Catalog/CatalogVariableModel.cs`](../../src/Servora.Application/Catalog/CatalogVariableModel.cs) | `CatalogVariableModel` | 95 |
| [`Catalog/CatalogVariableValidator.cs`](../../src/Servora.Application/Catalog/CatalogVariableValidator.cs) | `CatalogVariableValidator` | 251 |
| [`Catalog/ICatalogAdminService.cs`](../../src/Servora.Application/Catalog/ICatalogAdminService.cs) | `ICatalogAdminService` | 117 |
| [`Catalog/ICatalogImageStore.cs`](../../src/Servora.Application/Catalog/ICatalogImageStore.cs) | `ICatalogImageStore` | 35 |
| … 538 weitere | | |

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
