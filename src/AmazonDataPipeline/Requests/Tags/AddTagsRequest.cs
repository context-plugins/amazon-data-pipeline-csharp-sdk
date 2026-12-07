using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Tags;

/// <summary>
/// The inputs of the AddTags operation.
/// </summary>
public sealed record AddTagsRequest
{
    public required XAmzTargetAwsDataPipelineTagsApi XAmzTarget { get; init; }
}
