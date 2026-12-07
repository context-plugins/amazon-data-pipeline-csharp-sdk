using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the SetStatus operation.
/// </summary>
public sealed record SetStatusRequest
{
    public required XAmzTargetSetStatus XAmzTarget { get; init; }
}
