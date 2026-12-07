using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record InvalidRequestExceptionError
{
    /// <summary>
    /// Description of the error message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
