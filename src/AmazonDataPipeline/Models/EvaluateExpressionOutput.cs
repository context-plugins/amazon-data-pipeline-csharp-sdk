using System;
using System.Text.Json.Serialization;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Models;

public record EvaluateExpressionOutput
{
    /// <summary>
    /// The evaluated expression.
    /// </summary>
    [JsonPropertyName("evaluatedExpression")]
    public required string EvaluatedExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
