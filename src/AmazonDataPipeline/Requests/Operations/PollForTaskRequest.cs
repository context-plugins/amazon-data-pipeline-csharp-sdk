using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the PollForTask operation.
/// </summary>
public sealed record PollForTaskRequest
{
    public required XAmzTargetPollForTask XAmzTarget { get; init; }
}
