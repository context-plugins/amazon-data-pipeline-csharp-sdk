using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.PipelineRuns;

/// <summary>
/// The inputs of the ActivatePipeline2 operation.
/// </summary>
public sealed record ActivatePipeline2Request
{
    public required XAmzTarget XAmzTarget { get; init; }
}
