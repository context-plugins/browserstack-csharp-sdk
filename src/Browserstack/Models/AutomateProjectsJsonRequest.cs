using System.Text.Json.Serialization;
using Browserstack.Core.Models;

namespace Browserstack.Models;

public record AutomateProjectsJsonRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
