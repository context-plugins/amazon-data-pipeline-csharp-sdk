using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Extensions;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record PutPipelineDefinitionOutput
{
    /// <summary>
    /// The validation errors that are associated with the objects defined in pipelineObjects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationErrors")]
    public IReadOnlyList<ValidationError>? ValidationErrors { get; init; }

    /// <summary>
    /// The validation warnings that are associated with the objects defined in pipelineObjects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationWarnings")]
    public IReadOnlyList<ValidationWarning>? ValidationWarnings { get; init; }

    /// <summary>
    /// Indicates whether there were validation errors, and the pipeline definition is stored but cannot be activated until you correct the pipeline and call PutPipelineDefinition to commit the corrected pipeline.
    /// </summary>
    [JsonPropertyName("errored")]
    public required bool Errored { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutPipelineDefinitionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ValidationErrors.ValueEquals(other.ValidationErrors)
            && ValidationWarnings.ValueEquals(other.ValidationWarnings)
            && Errored.ValueEquals(other.Errored)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ValidationErrors);
        hash.AddValue(ValidationWarnings);
        hash.AddValue(Errored);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
