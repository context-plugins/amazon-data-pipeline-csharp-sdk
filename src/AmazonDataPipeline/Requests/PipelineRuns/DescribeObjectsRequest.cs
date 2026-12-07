using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.PipelineRuns;

/// <summary>
/// The inputs of the DescribeObjects operation.
/// </summary>
public sealed record DescribeObjectsRequest
{
    public required XAmzTargetDescribeObjects XAmzTarget { get; init; }
}
