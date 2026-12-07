using AmazonDataPipeline.Models.Enums;

namespace AmazonDataPipeline.Requests.PipelineObjects;

/// <summary>
/// The inputs of the GetPipelineDefinition operation.
/// </summary>
public sealed record GetPipelineDefinitionRequest
{
    public required XAmzTargetAwsDataPipelinePipelineObjectsApi XAmzTarget { get; init; }
}
