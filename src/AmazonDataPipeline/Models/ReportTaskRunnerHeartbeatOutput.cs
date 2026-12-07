using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record ReportTaskRunnerHeartbeatOutput
{
    /// <summary>
    /// Indicates whether the calling task runner should terminate.
    /// </summary>
    [JsonPropertyName("terminate")]
    public required bool Terminate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
