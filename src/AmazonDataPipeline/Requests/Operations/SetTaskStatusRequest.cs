using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the SetTaskStatus operation.
/// </summary>
public sealed record SetTaskStatusRequest
{
    public required XAmzTargetSetTaskStatus XAmzTarget { get; init; }
}
