using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the EvaluateExpression operation.
/// </summary>
public sealed record EvaluateExpressionRequest
{
    public required XAmzTargetEvaluateExpression XAmzTarget { get; init; }
}
