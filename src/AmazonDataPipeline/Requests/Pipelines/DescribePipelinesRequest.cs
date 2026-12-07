using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the DescribePipelines operation.
/// </summary>
public sealed record DescribePipelinesRequest
{
    public required XAmzTargetDescribePipelines XAmzTarget { get; init; }
}
