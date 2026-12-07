using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the ActivatePipeline operation.
/// </summary>
public sealed record ActivatePipelineRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
