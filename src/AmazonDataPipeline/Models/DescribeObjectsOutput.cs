using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Extensions;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record DescribeObjectsOutput
{
    /// <summary>
    /// An array of object definitions.
    /// </summary>
    [JsonPropertyName("pipelineObjects")]
    public required IReadOnlyList<PipelineObject> PipelineObjects
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The starting point for the next page of results. To view the next page of results, call DescribeObjects again with this marker value. If the value is null, there are no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// Indicates whether there are more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasMoreResults")]
    public bool? HasMoreResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeObjectsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineObjects.ValueEquals(other.PipelineObjects)
            && Marker.ValueEquals(other.Marker)
            && HasMoreResults.ValueEquals(other.HasMoreResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineObjects);
        hash.AddValue(Marker);
        hash.AddValue(HasMoreResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
