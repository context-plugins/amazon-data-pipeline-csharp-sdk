using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Extensions;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record ActivatePipelineInput
{
    /// <summary>
    /// The ID of the pipeline.
    /// </summary>
    [JsonPropertyName("pipelineId")]
    public required string PipelineId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of parameter values to pass to the pipeline at activation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterValues")]
    public IReadOnlyList<ParameterValue>? ParameterValues { get; init; }

    /// <summary>
    /// The date and time to resume the pipeline. By default, the pipeline resumes from the last completed execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimestamp")]
    public DateTimeOffset? StartTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActivatePipelineInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineId.ValueEquals(other.PipelineId)
            && ParameterValues.ValueEquals(other.ParameterValues)
            && StartTimestamp.ValueEquals(other.StartTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineId);
        hash.AddValue(ParameterValues);
        hash.AddValue(StartTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
