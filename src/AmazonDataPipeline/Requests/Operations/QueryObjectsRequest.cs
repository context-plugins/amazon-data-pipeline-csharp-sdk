using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Operations;

/// <summary>
/// The inputs of the QueryObjects operation.
/// </summary>
public sealed record QueryObjectsRequest
{
    public required XAmzTargetQueryObjects XAmzTarget { get; init; }
}
