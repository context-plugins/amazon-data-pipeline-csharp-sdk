using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Tags;

/// <summary>
/// The inputs of the RemoveTags operation.
/// </summary>
public sealed record RemoveTagsRequest
{
    public required XAmzTargetRemoveTags XAmzTarget { get; init; }
}
