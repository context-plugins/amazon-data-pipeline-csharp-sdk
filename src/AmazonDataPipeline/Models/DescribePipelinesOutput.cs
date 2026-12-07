using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Extensions;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record DescribePipelinesOutput
{
    /// <summary>
    /// An array of descriptions for the specified pipelines.
    /// </summary>
    [JsonPropertyName("pipelineDescriptionList")]
    public required IReadOnlyList<PipelineDescription> PipelineDescriptionList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribePipelinesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineDescriptionList.ValueEquals(other.PipelineDescriptionList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineDescriptionList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
