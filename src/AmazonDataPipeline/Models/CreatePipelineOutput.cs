using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record CreatePipelineOutput
{
    /// <summary>
    /// The ID that AWS Data Pipeline assigns the newly created pipeline. For example, df-06372391ZG65EXAMPLE.
    /// </summary>
    [JsonPropertyName("pipelineId")]
    public required string PipelineId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
