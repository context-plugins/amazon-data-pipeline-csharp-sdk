using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the DeletePipeline operation.
/// </summary>
public sealed record DeletePipelineRequest
{
    public required XAmzTargetDeletePipeline XAmzTarget { get; init; }
}
