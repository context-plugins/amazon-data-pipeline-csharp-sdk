using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the DeactivatePipeline operation.
/// </summary>
public sealed record DeactivatePipelineRequest
{
    public required XAmzTargetDeactivatePipeline XAmzTarget { get; init; }
}
