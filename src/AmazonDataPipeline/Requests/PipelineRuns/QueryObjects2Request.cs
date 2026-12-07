using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.PipelineRuns;

/// <summary>
/// The inputs of the QueryObjects2 operation.
/// </summary>
public sealed record QueryObjects2Request
{
    public required XAmzTargetQueryObjects XAmzTarget { get; init; }
}
