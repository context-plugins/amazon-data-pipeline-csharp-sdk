using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Extensions;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record ValidationWarning
{
    /// <summary>
    /// The identifier of the object that contains the validation warning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// A description of the validation warning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warnings")]
    public IReadOnlyList<string>? Warnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ValidationWarning? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Warnings.ValueEquals(other.Warnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Warnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
