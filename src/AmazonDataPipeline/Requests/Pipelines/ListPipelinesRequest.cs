using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the ListPipelines operation.
/// </summary>
public sealed record ListPipelinesRequest
{
    public required XAmzTargetListPipelines XAmzTarget { get; init; }
}
