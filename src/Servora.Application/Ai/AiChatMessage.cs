using System.Text.Json.Nodes;

namespace Servora.Application.Ai;

/// <summary>A provider-neutral chat message.</summary>
/// <param name="Role">The role.</param>
/// <param name="Content">The text content.</param>
public sealed record AiChatMessage(AiChatRole Role, string Content)
{
    /// <summary>Gets the tool calls of an assistant message.</summary>
    public IReadOnlyList<AiToolCallRequest> ToolCalls { get; init; } = [];

    /// <summary>Gets the call identifier a tool message answers.</summary>
    public string? ToolCallId { get; init; }

    /// <summary>Gets the tool name a tool message answers.</summary>
    public string? ToolName { get; init; }

    /// <summary>Gets the provider's original content blocks of an assistant message (sent back unchanged).</summary>
    public JsonArray? ProviderContent { get; init; }

    /// <summary>Creates a user message.</summary>
    /// <param name="content">The text.</param>
    /// <returns>The message.</returns>
    public static AiChatMessage User(string content) => new(AiChatRole.User, content);

    /// <summary>Creates an assistant message.</summary>
    /// <param name="content">The text.</param>
    /// <param name="toolCalls">The tool calls.</param>
    /// <returns>The message.</returns>
    public static AiChatMessage Assistant(string content, IReadOnlyList<AiToolCallRequest>? toolCalls = null) =>
        new(AiChatRole.Assistant, content) { ToolCalls = toolCalls ?? [] };

    /// <summary>Creates the assistant message that continues a conversation after a response.</summary>
    /// <param name="response">The response.</param>
    /// <returns>The message.</returns>
    public static AiChatMessage FromResponse(AiChatResponse response) =>
        Assistant(response.Content, response.ToolCalls) with { ProviderContent = response.ProviderContent };

    /// <summary>Creates a tool result message.</summary>
    /// <param name="call">The answered call.</param>
    /// <param name="content">The result text.</param>
    /// <returns>The message.</returns>
    public static AiChatMessage ToolResult(AiToolCallRequest call, string content) =>
        new(AiChatRole.Tool, content) { ToolCallId = call.Id, ToolName = call.Name };
}
