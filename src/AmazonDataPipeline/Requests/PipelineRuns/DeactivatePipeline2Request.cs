using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.PipelineRuns;

/// <summary>
/// The inputs of the DeactivatePipeline2 operation.
/// </summary>
public sealed record DeactivatePipeline2Request
{
    public required XAmzTargetDeactivatePipeline XAmzTarget { get; init; }
}
