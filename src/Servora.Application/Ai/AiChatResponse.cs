using System.Text.Json.Nodes;

namespace Servora.Application.Ai;

/// <summary>A provider-neutral chat completion response.</summary>
/// <param name="Content">The text output.</param>
/// <param name="ToolCalls">The requested tool calls.</param>
/// <param name="FinishReason">The provider's finish / stop reason.</param>
/// <param name="InputTokens">Input tokens reported by the provider.</param>
/// <param name="OutputTokens">Output tokens reported by the provider.</param>
public sealed record AiChatResponse(string Content, IReadOnlyList<AiToolCallRequest> ToolCalls, string? FinishReason, int InputTokens, int OutputTokens)
{
    /// <summary>
    /// Gets the provider's original content blocks. Providers whose models think between tool calls need them back
    /// unchanged, see <see cref="AiChatMessage.FromResponse"/>.
    /// </summary>
    public JsonArray? ProviderContent { get; init; }
}
