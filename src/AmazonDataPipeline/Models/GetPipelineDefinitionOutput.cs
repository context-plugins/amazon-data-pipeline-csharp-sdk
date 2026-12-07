using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Extensions;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record GetPipelineDefinitionOutput
{
    /// <summary>
    /// The objects defined in the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineObjects")]
    public IReadOnlyList<PipelineObject>? PipelineObjects { get; init; }

    /// <summary>
    /// The parameter objects used in the pipeline definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterObjects")]
    public IReadOnlyList<ParameterObject>? ParameterObjects { get; init; }

    /// <summary>
    /// The parameter values used in the pipeline definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterValues")]
    public IReadOnlyList<ParameterValue>? ParameterValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPipelineDefinitionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineObjects.ValueEquals(other.PipelineObjects)
            && ParameterObjects.ValueEquals(other.ParameterObjects)
            && ParameterValues.ValueEquals(other.ParameterValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineObjects);
        hash.AddValue(ParameterObjects);
        hash.AddValue(ParameterValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
