using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Extensions;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record PutPipelineDefinitionInput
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
    /// The objects that define the pipeline. These objects overwrite the existing pipeline definition.
    /// </summary>
    [JsonPropertyName("pipelineObjects")]
    public required IReadOnlyList<PipelineObject> PipelineObjects
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parameter objects used with the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterObjects")]
    public IReadOnlyList<ParameterObject>? ParameterObjects { get; init; }

    /// <summary>
    /// The parameter values used with the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterValues")]
    public IReadOnlyList<ParameterValue>? ParameterValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutPipelineDefinitionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineId.ValueEquals(other.PipelineId)
            && PipelineObjects.ValueEquals(other.PipelineObjects)
            && ParameterObjects.ValueEquals(other.ParameterObjects)
            && ParameterValues.ValueEquals(other.ParameterValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineId);
        hash.AddValue(PipelineObjects);
        hash.AddValue(ParameterObjects);
        hash.AddValue(ParameterValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
