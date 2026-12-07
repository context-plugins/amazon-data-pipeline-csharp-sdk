using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the CreatePipeline operation.
/// </summary>
public sealed record CreatePipelineRequest
{
    public required XAmzTargetAwsDataPipelinePipelinesApi XAmzTarget { get; init; }
}
